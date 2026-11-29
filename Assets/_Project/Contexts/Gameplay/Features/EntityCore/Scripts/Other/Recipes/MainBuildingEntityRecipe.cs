using Gameplay.Features.ApplyDamage;
using Gameplay.Features.DefenceBuilding;
using Gameplay.Features.LifeCycle;
using Gameplay.Features.MovementFeature;
using Gameplay.Features.TeamsFeature;
using Persistance.Features.EntityCore;
using Template.Scripts.Utils;

namespace Gameplay.Features.EntityCore.Features.Scripts.Other.Recipes
{
    public class MainBuildingEntityRecipe : IEntityRecipe
    {
        private readonly IEntityConfigService _entityConfigService;
        
        private MainCastleEntityConfig _mainCastleEntityConfig;

        public MainBuildingEntityRecipe(IEntityConfigService entityConfigService)
        {
            _entityConfigService = entityConfigService;
        }

        public EntityType Type => EntityType.MainCastle;
        
        public void Build(Entity entity)
        {
            _mainCastleEntityConfig = _entityConfigService.Get<MainCastleEntityConfig>(Type);
            
            entity
                .Add(new MaxHealth(_mainCastleEntityConfig.MaxHealth))
                .Add(new CurrentHealth(_mainCastleEntityConfig.MaxHealth))
                .Add(new IsDead(false))
                .Add(new TakeDamageRequest())
                .Add(new TakeDamageEvent())
                .Add(new Team(TeamsType.MainBuilding))
                .Add(new IsMainBuilding())
                .AddSystem(new ApplyDamageSystem())
                .AddSystem(new DeathSystem());

            IsDead isDead = entity.Get<IsDead>();
            CurrentHealth currentHealth = entity.Get<CurrentHealth>();

            CanMove canMove = new CanMove();
            canMove.Add(new FuncCondition(() => !isDead.Value));

            CanRotate canRotate = new CanRotate();
            canRotate.Add(new FuncCondition(() => !isDead.Value));

            MustDie mustDie = new MustDie();
            mustDie.Add(new FuncCondition(() => currentHealth.Value <= 0));

            CanApplyDamage canApplyDamage = new CanApplyDamage();
            canApplyDamage.Add(new FuncCondition(() => !isDead.Value));

            MustDieTriggers mustDieTriggers = new MustDieTriggers();
            mustDieTriggers.On(currentHealth);

            entity
                .Add(canMove)
                .Add(canRotate)
                .Add(mustDie)
                .Add(canApplyDamage)
                .Add(mustDieTriggers);
        }
    }
}