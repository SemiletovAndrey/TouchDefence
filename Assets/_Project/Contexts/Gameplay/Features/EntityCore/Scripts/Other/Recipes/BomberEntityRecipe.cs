using Contexts.Scripts.Utilities;
using Gameplay.Features.AI;
using Gameplay.Features.ApplyDamage;
using Gameplay.Features.Enemy;
using Gameplay.Features.EntityCore.Features.Attack;
using Gameplay.Features.LifeCycle;
using Gameplay.Features.MovementFeature;
using Gameplay.Features.Sensers;
using Gameplay.Features.TeamsFeature;
using Persistance.Features.EntityCore;
using Template.Scripts.Utils;

namespace Gameplay.Features.EntityCore.Features.Scripts.Other.Recipes
{
    public class BomberEntityRecipe : IEntityRecipe
    {
        private readonly IColliderRegistryService _colliderRegistryService;
        private readonly IEntityConfigService _entityConfigService;
        
        private BomberEntityConfig _bomberEntityConfig;

        public BomberEntityRecipe(IColliderRegistryService colliderRegistryService, IEntityConfigService entityConfigService)
        {
            _colliderRegistryService = colliderRegistryService;
            _entityConfigService = entityConfigService;
        }
        
        public EntityType Type => EntityType.Bomber;

        public void Build(Entity entity)
        {
            _bomberEntityConfig = _entityConfigService.Get<BomberEntityConfig>(Type);
            
            //Move
            entity
                .Add(new MoveDirection())
                .Add(new MoveSpeed(_bomberEntityConfig.MoveSpeed))
                .Add(new RotationDirection())
                .Add(new RotationSpeed(_bomberEntityConfig.RotationSpeed))
                .Add(new IsMoving())
                .AddSystem(new RigidbodyMovementSystem())
                .AddSystem(new RigidbodyRotationSystem())
                .AddSystem(new BodyContactsDetectingSystem())
                .AddSystem(new BodyContactsEntitiesFilterSystem(_colliderRegistryService));

            //Life
            entity
                .Add(new MaxHealth(_bomberEntityConfig.MaxHealth))
                .Add(new CurrentHealth(_bomberEntityConfig.MaxHealth))
                .Add(new IsDead(false))
                .Add(new TakeDamageRequest())
                .Add(new TakeDamageEvent())
                .Add(new InDeathProcess())
                .Add(new DeathProcessInitialTime(_bomberEntityConfig.DeathProcessTime))
                .Add(new DeathProcessCurrentTime())
                .Add(new ContactDetectingMask(Layers.MainBuildingMask))
                .Add(new ContactCollidersBuffer(64))
                .Add(new ContactEntitiesBuffer(64))
                .Add(new Team(TeamsType.Enemies))
                .AddSystem(new ApplyDamageSystem())
                .AddSystem(new DeathSystem())
                .AddSystem(new DeathProcessTimerSystem())
                .AddSystem(new DisableCollidersOnDeathSystem())
                .AddSystem(new SelfReleaseSystem());
            
            //Attack
            entity
                .Add(new SplashTargetMask(Layers.MainBuildingMask))
                .Add(new SplashAttackDamage(_bomberEntityConfig.SplashDamage))
                .Add(new SplashAttackRadius(_bomberEntityConfig.SplashRadius))
                .Add(new SplashHitCollidersBuffer(64))
                .Add(new AttackProcessInitialTime(_bomberEntityConfig.AttackProcessTime))
                .Add(new AttackProcessCurrentTime())
                .Add(new InAttackProcess())
                .Add(new AttackDelayTime(_bomberEntityConfig.AttackDelayTime))
                .Add(new StartAttackRequest())
                .Add(new StartAttackEvent())
                .Add(new EndAttackEvent())
                .Add(new AttackDelayEndEvent())
                .Add(new AttackCancelEvent())
                .Add(new CurrentTarget())
                .AddSystem(new StartAttackSystem())
                .AddSystem(new AttackProcessTimerSystem())
                .AddSystem(new EndAttackSystem())
                .AddSystem(new AttackDelayEndTriggerSystem())
                .AddSystem(new SplashAttackSystem(_colliderRegistryService))
                .AddSystem(new SelfDestructAfterAttackSystem());

            IsDead isDead = entity.Get<IsDead>();
            IsMoving isMoving = entity.Get<IsMoving>();
            CurrentHealth currentHealth = entity.Get<CurrentHealth>();
            InAttackProcess inAttackProcess = entity.Get<InAttackProcess>();
            InDeathProcess inDeathProcess = entity.Get<InDeathProcess>();

            CanMove canMove = new CanMove();
            canMove.Add(new FuncCondition(() => !isDead.Value));

            CanRotate canRotate = new CanRotate();
            canRotate.Add(new FuncCondition(() => !isDead.Value));

            MustDie mustDie = new MustDie();
            mustDie.Add(new FuncCondition(() => currentHealth.Value <= 0));

            MustSelfRelease mustSelfRelease = new MustSelfRelease();
            mustSelfRelease.Add(new FuncCondition(() => isDead.Value))
                .Add(new FuncCondition(() => inDeathProcess.Value == false));

            CanApplyDamage canApplyDamage = new CanApplyDamage();
            canApplyDamage.Add(new FuncCondition(() => !isDead.Value));

            MustDieTriggers mustDieTriggers = new MustDieTriggers();
            mustDieTriggers.On(currentHealth);

            MustSelfReleaseTriggers mustSelfReleaseTriggers = new MustSelfReleaseTriggers();
            mustSelfReleaseTriggers.On(isDead);
            mustSelfReleaseTriggers.On(inDeathProcess);
            
            CanStartAttack canStartAttack = new CanStartAttack();
            canStartAttack.Add(new FuncCondition(() => !isDead.Value));
            canStartAttack.Add(new FuncCondition(() => !inAttackProcess.Value));
            canStartAttack.Add(new FuncCondition(() => !isMoving.Value));

            entity
                .Add(canMove)
                .Add(canStartAttack)
                .Add(canRotate)
                .Add(mustDie)
                .Add(mustSelfRelease)
                .Add(canApplyDamage)
                .Add(mustDieTriggers)
                .Add(mustSelfReleaseTriggers);
        }
    }
}