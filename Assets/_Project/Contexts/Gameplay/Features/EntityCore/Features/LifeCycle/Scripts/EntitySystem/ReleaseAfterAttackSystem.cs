using System;
using Contexts.Scripts.Utilities.Reactive;
using Gameplay.Features.EntityCore.Features.Attack;
using Persistance.Features.EntityCore;
using UnityEngine;

namespace Gameplay.Features.LifeCycle
{
    public class ReleaseAfterAttackSystem : IInitializableSystem, IDisposableSystem
    {
        private Entity _self;
        private ReactiveEvent _endAttackEvent;

        private IDisposable _endAttackDisposable;

        public void OnInit(Entity entity)
        {
            _self = entity;
            _endAttackEvent = entity.Get<EndAttackEvent>();

            _endAttackDisposable = _endAttackEvent.Subscribe(OnEndAttack);
        }

        public void OnDispose()
        {
            _endAttackDisposable?.Dispose();
        }

        private void OnEndAttack()
        {
            _self.Release();
        }
    }
}