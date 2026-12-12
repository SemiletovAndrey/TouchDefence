using Contexts.Scripts.Utilities;
using Gameplay.Features.EntityCore;
using Persistance.Features.EntityCore;
using Persistance.Features.Wallet;
using UnityEngine;

namespace Gameplay.Features.PlayerActions
{
    public class PlaceMineClickAction : IPlayerAction
    {
        private const float RayHeight = 50f;

        private static readonly LayerMask BlockersMask = Layers.ProjectileMask.value | Layers.MainBuildingMask.value;

        private readonly IEntityFactory _entityFactory;
        private readonly IWalletService _walletService;
        private readonly IEntityConfigService _entityConfigService;

        public PlaceMineClickAction(IEntityFactory entityFactory, IWalletService walletService,
            IEntityConfigService entityConfigService)
        {
            _entityFactory = entityFactory;
            _walletService = walletService;
            _entityConfigService = entityConfigService;
        }
        
        public PlayerActionType Type => PlayerActionType.Mine;
        public CurrencyTypes CostCurrency => CurrencyTypes.Gold;
        public int Cost => _entityConfigService.Get<MineEntityConfig>(EntityType.Mine).Cost;

        public void Execute(Vector3 worldPoint)
        {
            MineEntityConfig config = _entityConfigService.Get<MineEntityConfig>(EntityType.Mine);

            if (!TryGetPlacementPoint(worldPoint, config.PlacementRadius, out Vector3 placePoint))
                return;

            if (!_walletService.EnoughCurrency(CurrencyTypes.Gold, config.Cost))
                return;

            _entityFactory.Create(EntityType.Mine, placePoint);
            
            _walletService.SpendCurrency(CurrencyTypes.Gold, config.Cost);
        }

        private bool TryGetPlacementPoint(Vector3 point, float clearance, out Vector3 placePoint)
        {
            placePoint = default;
            
            Vector3 origin = point + Vector3.up * RayHeight;

            if (!Physics.Raycast(origin, Vector3.down, out RaycastHit hit, RayHeight * 2f,
                    Layers.EnvironmentMask, QueryTriggerInteraction.Ignore))
                return false;

            if (Physics.CheckSphere(hit.point, clearance, BlockersMask, QueryTriggerInteraction.Collide))
                return false;

            placePoint = hit.point;
            return true;
        }
    }
}