using Contexts.Scripts.Utilities.Reactive;
using Gameplay.Features.MovementFeature;
using Gameplay.Features.Sensers;
using Gameplay.Features.StateMachine;
using Persistance.Features.EntityCore;
using UnityEngine;

namespace Gameplay.Features.AI
{
    public class MoveToTargetState : State, IUpdatableState
    {
        private readonly ReactiveVariable<Entity> _currentTarget;
        private readonly ReactiveVariable<Vector3> _movementDirection;
        private readonly ReactiveVariable<Vector3> _rotationDirection;
        private readonly Transform _body;

        public MoveToTargetState(Entity entity)
        {
            _currentTarget = entity.Get<CurrentTarget>();
            _movementDirection = entity.Get<MoveDirection>();
            _rotationDirection = entity.Get<RotationDirection>();
            _body = entity.Get<BodyTransform>().Transform;
        }

        public override void Exit()
        {
            base.Exit();

            _movementDirection.Value = Vector3.zero;
        }

        public void Update(float deltaTime)
        {
            Entity target = _currentTarget.Value;

            if (target == null)
            {
                _movementDirection.Value = Vector3.zero;
                return;
            }

            Vector3 toTarget = target.Get<BodyTransform>().Transform.position - _body.position;
            toTarget.y = 0f;

            if (toTarget.sqrMagnitude < 0.0001f)
            {
                _movementDirection.Value = Vector3.zero;
                return;
            }

            Vector3 direction = toTarget.normalized;
            _movementDirection.Value = direction;
            _rotationDirection.Value = direction;
        }
    }
}