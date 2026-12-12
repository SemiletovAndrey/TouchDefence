using Gameplay.Features.EntityCore.Features.Attack;
using Persistance.Features.EntityCore;
using Persistance.Features.Wallet;
using UnityEngine;

namespace Gameplay.Features.PlayerActions
{
    public class ExplosionClickAction : IPlayerAction
    {
        private IEntityFactory _entityFactory;

        public ExplosionClickAction(IEntityFactory entityFactory)
        {
            _entityFactory = entityFactory;
        }

        public PlayerActionType Type => PlayerActionType.Explosion;
        public CurrencyTypes CostCurrency => CurrencyTypes.Gold;
        public int Cost => 0;

        public void Execute(Vector3 worldPoint)
        {
            Entity explosion = _entityFactory.Create(EntityType.Explosion, worldPoint);
            explosion.Get<StartAttackRequest>().Invoke();
        }
    }
}