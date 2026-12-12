using System.Collections.Generic;
using Template.Features.ClassFactory;
using UnityEngine;
using Zenject;

namespace Template.Features.UIExtensions
{
    public class SpawnableElementsListView<TElement> : ElementsListView<TElement> where TElement : MonoBehaviour, IView
    {
        [SerializeField] private TElement _prefab;

        private readonly Dictionary<TElement, TElement> _prefabOf = new();
        private readonly Dictionary<TElement, Stack<TElement>> _free = new();

        private IClassFactory _classFactory;

        [Inject]
        private void Construct(IClassFactory classFactory) => _classFactory = classFactory;

        public TElement Create() => Create(_prefab);

        public TElement Create(TElement prefab)
        {
            TElement element = Rent(prefab);
            Add(element);
            return element;
        }

        public void Release(TElement element)
        {
            if (element == null)
                return;

            Remove(element);

            if (!_prefabOf.TryGetValue(element, out TElement prefab))
            {
                Destroy(element.gameObject);
                return;
            }

            OnReleased(element);
            element.gameObject.SetActive(false);
            _free[prefab].Push(element);
        }

        public void Clear()
        {
            for (int i = Elements.Count - 1; i >= 0; i--)
                Release(Elements[i]);
        }

        protected virtual TElement Spawn(TElement prefab) =>
            _classFactory.CreateMonoBehaviour(prefab, Parent);
        
        protected virtual void OnReleased(TElement element) { }

        private TElement Rent(TElement prefab)
        {
            if (!_free.TryGetValue(prefab, out Stack<TElement> pool))
                _free[prefab] = pool = new Stack<TElement>();

            while (pool.Count > 0)
            {
                TElement pooled = pool.Pop();
                if (pooled == null)
                    continue;

                pooled.gameObject.SetActive(true);
                pooled.transform.SetAsLastSibling();
                return pooled;
            }

            TElement created = Spawn(prefab);
            _prefabOf[created] = prefab;
            return created;
        }
    }
}