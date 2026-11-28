using Contexts.Scripts.Utilities.Reactive;
using Gameplay.Features.EntityCore.Features.Attack;
using Gameplay.Features.StateMachine;
using Persistance.Features.EntityCore;
using UnityEngine;

namespace Gameplay.Features.AI
{
    public class StartAttackState : State, IUpdatableState
    {
        private readonly ReactiveEvent _startAttackRequest;

        public StartAttackState(Entity entity)
        {
            _startAttackRequest = entity.Get<StartAttackRequest>();
        }

        public override void Enter()
        {
            base.Enter();

            Debug.Log($"START ATTACK STATE");
            _startAttackRequest.Invoke();
        }

        public void Update(float deltaTime)
        {
            
        }
    }
}