using System;
using Contexts.Scripts.Utilities.Reactive;
using Cysharp.Threading.Tasks;
using Game.GameCore.Features.VFX;
using Persistance.Features.EntityCore;
using UnityEngine;
using Zenject;

namespace Gameplay.Features.EntityCore.Features.Attack
{
    public class SplashAttackRadiusVFXView : EntityView
    {
        [SerializeField] private VFXType _vfxType;
        [SerializeField] private Transform _center;

        [Tooltip("Диаметр префаба индикатора при scale = 1")]
        [SerializeField] private float _baseDiameter = 1f;

        [Header("Debug")]
        [SerializeField] private bool _drawGizmos = true;
        [SerializeField] private float _previewRadius = 3f;

        private IVFXSystem _vfxSystem;

        private ReactiveVariable<float> _radius;

        private IDisposable _startDisposable;
        private IDisposable _delayEndDisposable;
        private IDisposable _cancelDisposable;

        private BaseVFXView _indicator;
        private int _showVersion;

        [Inject]
        private void Construct(IVFXSystem vfxSystem)
        {
            _vfxSystem = vfxSystem;
        }

        protected override void OnEntityStartWork(Entity entity)
        {
            _radius = entity.Get<SplashAttackRadius>();

            _startDisposable = entity.Get<AttackDelayEndEvent>().Subscribe(OnStart);
            _cancelDisposable = entity.Get<AttackCancelEvent>().Subscribe(Hide);
        }

        public override void Cleanup(Entity entity)
        {
            base.Cleanup(entity);

            _startDisposable?.Dispose();
            _delayEndDisposable?.Dispose();
            _cancelDisposable?.Dispose();

            Hide();
        }

        private void OnStart()
        {
            ShowAsync().Forget();
        }

        private async UniTaskVoid ShowAsync()
        {
            Hide();

            int version = ++_showVersion;

            BaseVFXView view = await _vfxSystem.Spawn<BaseVFXView>(
                _vfxType,
                parent: null,
                position: _center.position);
            
            if (version != _showVersion)
            {
                _vfxSystem.Release(view);
                return;
            }

            if (view == null)
                return;

            float scale = _radius.Value * 2f / _baseDiameter;
            view.transform.localScale = new Vector3(scale, scale, scale);

            _indicator = view;
        }

        private void Hide()
        {
            _showVersion++;

            if (_indicator == null)
                return;

            _vfxSystem.Release(_indicator);
            _indicator = null;
        }

        private void OnDrawGizmosSelected()
        {
            if (!_drawGizmos)
                return;

            float radius = _radius != null ? _radius.Value : _previewRadius;
            Transform center = _center != null ? _center : transform;

            Gizmos.color = new Color(1f, 0.3f, 0.1f, 0.9f);
            Gizmos.DrawWireSphere(center.position, radius);
        }
    }
}