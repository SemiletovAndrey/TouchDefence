using Gameplay.Features.AI;
using Persistance.Features.EntityCore;
using UnityEngine;
using Zenject;

namespace Contexts.Gameplay.Scripts
{
    public class TestGameplay : MonoBehaviour
    {
        private IEntityFactory _entityFactory;
        private IBrainsFactory _brainsFactory;

        private Entity _enemy1;
        private Entity _enemy2;

        [Inject]
        public void Construct(IEntityFactory entityFactory, IBrainsFactory brainsFactory)
        {
            _entityFactory = entityFactory;
            _brainsFactory = brainsFactory;
        }

        public void Run()
        {
            _entityFactory.Create(EntityType.MainCastle, Vector3.zero);
            
            _enemy1 = _entityFactory.Create(EntityType.Bomber, Vector3.zero + Vector3.forward * 5);
            _enemy2 = _entityFactory.Create(EntityType.Bomber, Vector3.zero + Vector3.forward * -5);

            _brainsFactory.Create(_enemy1, EntityType.Bomber);
            _brainsFactory.Create(_enemy2, EntityType.Bomber);
        }
    }
}