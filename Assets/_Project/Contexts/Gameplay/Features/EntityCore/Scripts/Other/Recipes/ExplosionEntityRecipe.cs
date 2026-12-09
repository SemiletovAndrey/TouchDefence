using Contexts.Scripts.Utilities;
using Gameplay.Features.EntityCore.Features.Attack;
using Gameplay.Features.LifeCycle;
using Gameplay.Features.PlayerActions;
using Gameplay.Features.Sensers;
using Persistance.Features.EntityCore;
using Template.Scripts.Utils;

namespace Gameplay.Features.EntityCore.Features.Scripts.Other.Recipes
{
    public class ExplosionEntityRecipe: IEntityRecipe
    {
        private readonly IColliderRegistryService _colliderRegistryService;
        private readonly IEntityConfigService _entityConfigService;

        private ExplosionEntityConfig _explosionEntityConfig;

        public ExplosionEntityRecipe(IColliderRegistryService colliderRegistryService, IEntityConfigService entityConfigService)
        {
            _colliderRegistryService = colliderRegistryService;
            _entityConfigService = entityConfigService;
        }
        
        public EntityType Type => EntityType.Explosion;

        public void Build(Entity entity)
        {
            _explosionEntityConfig = _entityConfigService.Get<ExplosionEntityConfig>(Type);
            
            //Attack
            entity
                .Add(new SplashTargetMask(Layers.EnemiesMask))
                .Add(new SplashAttackDamage(_explosionEntityConfig.Damage))
                .Add(new SplashAttackRadius(_explosionEntityConfig.Radius))
                .Add(new SplashHitCollidersBuffer(64))
                .Add(new AttackProcessInitialTime(_explosionEntityConfig.AttackProcessTime))
                .Add(new AttackProcessCurrentTime())
                .Add(new InAttackProcess())
                .Add(new AttackDelayTime(_explosionEntityConfig.AttackDelayTime))
                .Add(new StartAttackRequest())
                .Add(new StartAttackEvent())
                .Add(new AttackCancelEvent())
                .Add(new EndAttackEvent())
                .Add(new AttackDelayEndEvent())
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