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
        public EntityType Type => EntityType.MainCastle;
        
        public void Build(Entity entity)
        {
            entity
                .Add(new MaxHealth(100))
                .Add(new CurrentHealth(100))
                .Add(new IsDead(false))
                .Add(new TakeDamageRequest())
                .Add(new TakeDamageEvent())
                .Add(new Team(TeamsType.MainBuilding))
                .Add(new IsMainBuilding())
                .AddSystem(new ApplyDamageSystem())
                .AddSystem(new DeathSystem())
                .AddSystem(new SelfReleaseSystem());

            IsDead isDead = entity.Get<IsDead>();
            CurrentHealth currentHealth = entity.Get<CurrentHealth>();

            CanMove canMove = new CanMove();
            canMove.Add(new FuncCondition(() => !isDead.Value));

            CanRotate canRotate = new CanRotate();
            canRotate.Add(new FuncCondition(() => !isDead.Value));

            MustDie mustDie = new MustDie();
            mustDie.Add(new FuncCondition(() => currentHealth.Value <= 0));

            MustSelfRelease mustSelfRelease = new MustSelfRelease();
            mustSelfRelease.Add(new FuncCondition(() => isDead.Value));

            CanApplyDamage canApplyDamage = new CanApplyDamage();
            canApplyDamage.Add(new FuncCondition(() => !isDead.Value));

            MustDieTriggers mustDieTriggers = new MustDieTriggers();
            mustDieTriggers.On(currentHealth);

            MustSelfReleaseTriggers mustSelfReleaseTriggers = new MustSelfReleaseTriggers();
            mustSelfReleaseTriggers.On(isDead);

            entity
                .Add(canMove)
                .Add(canRotate)
                .Add(mustDie)
                .Add(mustSelfRelease)
                .Add(canApplyDamage)
                .Add(mustDieTriggers)
                .Add(mustSelfReleaseTriggers);
        }
    }
}