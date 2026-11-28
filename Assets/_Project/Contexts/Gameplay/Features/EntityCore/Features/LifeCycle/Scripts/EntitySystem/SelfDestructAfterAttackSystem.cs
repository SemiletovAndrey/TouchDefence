using System;
using Contexts.Scripts.Utilities.Reactive;
using Gameplay.Features.EntityCore.Features.Attack;
using Persistance.Features.EntityCore;

namespace Gameplay.Features.LifeCycle
{
    public class SelfDestructAfterAttackSystem : IInitializableSystem, IDisposableSystem
    {
        private ReactiveEvent _endAttackEvent;
        private ReactiveVariable<float> _currentHealth;

        private IDisposable _endAttackEventDisposable;

        public void OnInit(Entity entity)
        {
            _endAttackEvent = entity.Get<EndAttackEvent>();
            _currentHealth = entity.Get<CurrentHealth>();

            _endAttackEventDisposable = _endAttackEvent.Subscribe(OnEndAttack);
        }

        public void OnDispose()
        {
            _endAttackEventDisposable.Dispose();
        }

        private void OnEndAttack()
        {
            _currentHealth.Value = 0;
        }
    }
}