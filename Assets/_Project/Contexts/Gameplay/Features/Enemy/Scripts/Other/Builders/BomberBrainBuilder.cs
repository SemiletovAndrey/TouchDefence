using System;
using System.Collections.Generic;
using Contexts.Scripts.Utilities.Reactive;
using Gameplay.Features.AI;
using Gameplay.Features.AI.Scripts;
using Gameplay.Features.DefenceBuilding;
using Gameplay.Features.EntityCore.Features.Attack;
using Gameplay.Features.Sensers;
using Persistance.Features.EntityCore;
using Template.Scripts.Utils;
using UnityEngine;

namespace Gameplay.Features.Enemy
{
    public class BomberBrainBuilder : IBrainBuilder
    {
        private readonly IDefenseTargetService _defenseTargetService;

        public BomberBrainBuilder(IDefenseTargetService defenseTargetService)
        {
            _defenseTargetService = defenseTargetService;
        }

        public EntityType Type => EntityType.Bomber;

        public AiStateMachine Build(Entity entity)
        {
            Debug.Log($"Building {_defenseTargetService.Building}");
            return CreateBuildingAttackerStateMachine(entity, _defenseTargetService.Building);
        }

        private AiStateMachine CreateBuildingAttackerStateMachine(Entity entity, Entity building)
        {
            const float ExplodeDistance = 2f;

            ReactiveVariable<Entity> currentTarget = entity.Get<CurrentTarget>();
            currentTarget.Value = building;

            Transform body = entity.Get<BodyTransform>().Transform;

            MoveToTargetState moveState = new MoveToTargetState(entity);
            StartAttackState attackState = new StartAttackState(entity);

            FuncCondition reachedTarget = new FuncCondition(() =>
            {
                Entity target = currentTarget.Value;
                if (target == null)
                    return false;

                Vector3 toTarget = target.Get<BodyTransform>().Transform.position - body.position;
                toTarget.y = 0f;

                return toTarget.magnitude <= ExplodeDistance;
            });

            AiStateMachine stateMachine = new AiStateMachine(new List<IDisposable>());
            CompositeCondition canStartAttack = entity.Get<CanStartAttack>();

            EmptyState stoppedState = new EmptyState();

            FuncCondition stoppedToAttack = new FuncCondition(() => canStartAttack.Evaluate());

            stateMachine.AddState(moveState);
            stateMachine.AddState(stoppedState);
            stateMachine.AddState(attackState);

            stateMachine.AddTransition(moveState, stoppedState, reachedTarget);
            stateMachine.AddTransition(stoppedState, attackState, stoppedToAttack);
            return stateMachine;
        }
    }
}