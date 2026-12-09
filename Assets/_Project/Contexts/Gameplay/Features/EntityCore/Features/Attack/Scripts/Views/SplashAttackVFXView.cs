using System;
using Contexts.Scripts.Utilities.Reactive;
using Game.GameCore.Features.VFX;
using Persistance.Features.EntityCore;
using UnityEngine;
using Zenject;

namespace Gameplay.Features.EntityCore.Features.Attack
{
    public class SplashAttackVFXView : EntityView
    {
        [SerializeField] private VFXType _vfxType;
        [SerializeField] private Transform _effectSpwanPoint;
        
        private IVFXSystem _vfxSystem;
        
        private ReactiveEvent _attackDelayEndEvent;

        private IDisposable _attackDelayEndEventDisposable;

        [Inject]
        private void Construct(IVFXSystem vfxSystem)
        {
            _vfxSystem = vfxSystem;
        }

        protected override void OnEntityStartWork(Entity entity)
        {
            _attackDelayEndEvent = entity.Get<AttackDelayEndEvent>();

            _attackDelayEndEventDisposable = _attackDelayEndEvent.Subscribe(OnAttackDelayEnd);
        }

        public override void Cleanup(Entity entity)
        {
            base.Cleanup(entity);
            
            _attackDelayEndEventDisposable.Dispose();
        }

        private void OnAttackDelayEnd()
        {
            _vfxSystem.Spawn<VFXView>(_vfxType, _effectSpwanPoint);
        }
    }
}