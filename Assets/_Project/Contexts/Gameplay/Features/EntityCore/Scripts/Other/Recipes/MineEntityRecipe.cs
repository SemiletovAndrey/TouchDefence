using Contexts.Scripts.Utilities;
using Gameplay.Features.AI;
using Gameplay.Features.ContactTakeDamage;
using Gameplay.Features.EntityCore.Features.Attack;
using Gameplay.Features.LifeCycle;
using Gameplay.Features.PlayerActions;
using Gameplay.Features.Sensers;
using Gameplay.Features.TeamsFeature;
using Persistance.Features.EntityCore;
using Template.Scripts.Utils;

namespace Gameplay.Features.EntityCore.Features.Scripts.Other.Recipes
{
    public class MineEntityRecipe : IEntityRecipe
    {
        private readonly IColliderRegistryService _colliderRegistryService;
        private readonly IEntityConfigService _entityConfigService;

        private MineEntityConfig _mineEntityConfig;

        public MineEntityRecipe(IColliderRegistryService colliderRegistryService, IEntityConfigService entityConfigService)
        {
            _colliderRegistryService = colliderRegistryService;
            _entityConfigService = entityConfigService;
        }
        
        public EntityType Type => EntityType.Mine;

        public void Build(Entity entity)
        {
            _mineEntityConfig = _entityConfigService.Get<MineEntityConfig>(Type);
            
            entity
                .AddSystem(new BodyContactsDetectingSystem())
                .AddSystem(new BodyContactsEntitiesFilterSystem(_colliderRegistryService));

            entity
                .Add(new ContactDetectingMask(Layers.EnemiesMask))
                .Add(new ContactCollidersBuffer(64))
                .Add(new ContactEntitiesBuffer(64))
                .Add(new Team(TeamsType.MainBuilding))
                .AddSystem(new AttackRequestFromContactSystem());
            
            //Attack
            entity
                .Add(new SplashTargetMask(Layers.EnemiesMask))
                .Add(new SplashAttackDamage(_mineEntityConfig.SplashDamage))
                .Add(new SplashAttackRadius(_mineEntityConfig.SplashRadius))
                .Add(new SplashHitCollidersBuffer(64))
                .Add(new AttackProcessInitialTime(_mineEntityConfig.AttackProcessTime))
                .Add(new AttackProcessCurrentTime())
                .Add(new InAttackProcess())
                .Add(new AttackDelayTime(_mineEntityConfig.AttackDelayTime))
                .Add(new StartAttackRequest())
                .Add(new StartAttackEvent())
                .Add(new AttackCancelEvent())
                .Add(new EndAttackEvent())
                .Add(new AttackDelayEndEvent())
                .Add(new CurrentTarget())
                .AddSystem(new StartAttackSystem())
                .AddSystem(new AttackProcessTimerSystem())
                .AddSystem(new EndAttackSystem())
                .AddSystem(new AttackDelayEndTriggerSystem())
                .AddSystem(new SplashAttackSystem(_colliderRegistryService))
                .AddSystem(new ReleaseAfterAttackSystem());

            InAttackProcess inAttackProcess = entity.Get<InAttackProcess>();

            CanStartAttack canStartAttack = new CanStartAttack();
            canStartAttack.Add(new FuncCondition(() => !inAttackProcess.Value));

            entity
                .Add(canStartAttack);
        }
    }
}