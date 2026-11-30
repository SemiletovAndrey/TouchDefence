using Gameplay.Features.EntityCore;
using Persistance.Features.EntityCore;
using Persistance.Features.Wallet;
using UnityEngine;

namespace Gameplay.Features.PlayerActions
{
    public class PlaceMineClickAction : IClickAction
    {
        private readonly IEntityFactory _entityFactory;
        private readonly IWalletService _walletService;
        private readonly IEntityConfigService _entityConfigService;

        public PlaceMineClickAction(IEntityFactory entityFactory, IWalletService walletService, IEntityConfigService entityConfigService)
        {
            _entityFactory = entityFactory;
            _walletService = walletService;
            _entityConfigService = entityConfigService;
        }

        public void Execute(Vector3 worldPoint)
        {
            int cost = _entityConfigService.Get<MineEntityConfig>(EntityType.Mine).Cost;

            if (!_walletService.EnoughCurrency(CurrencyTypes.Gold, cost))
                return;

            _entityFactory.Create(EntityType.Mine, worldPoint);

            _walletService.SpendCurrency(CurrencyTypes.Gold, cost);
        }
    }
}