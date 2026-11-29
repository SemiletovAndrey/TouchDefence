using Gameplay.Features.EntityCore.Features.Attack;
using Persistance.Features.EntityCore;
using UnityEngine;

namespace Gameplay.Features.PlayerActions
{
    public class ExplosionClickAction : IClickAction
    {
        private IEntityFactory _entityFactory;

        public ExplosionClickAction(IEntityFactory entityFactory)
        {
            _entityFactory = entityFactory;
        }

        public void Execute(Vector3 worldPoint)
        {
            Entity explosion = _entityFactory.Create(EntityType.Explosion, worldPoint);
            explosion.Get<StartAttackRequest>().Invoke();
        }
    }
}