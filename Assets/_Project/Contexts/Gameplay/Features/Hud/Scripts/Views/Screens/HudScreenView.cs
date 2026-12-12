using Cysharp.Threading.Tasks;
using Gameplay.Features.EntityCore.Features.LifeCycle;
using Gameplay.Features.PlayerActions;
using Persistance.Features.Wallet;
using Template.Features.ScreenNavigator;
using Template.Features.UIExtensions;
using UnityEngine;

namespace Gameplay.Features.Hud
{
    public class HudScreenView : AnimatedActivatableScreen<HudScreenPayload>, IHudView
    {
        [SerializeField] private WalletView _walletView;
        [SerializeField] private TextView _stageTextView;
        [SerializeField] private EntitiesHealthDisplay _entitiesHealthDisplay;
        [SerializeField] private PlayerActionsPanelView _playerActionsPanelView;
        
        public IWalletView WalletView => _walletView;
        public TextView StageTextView => _stageTextView;
        public IEntitiesHealthDisplay EntitiesHealthDisplay => _entitiesHealthDisplay;
        public IPlayerActionsPanelView PlayerActionsPanelView => _playerActionsPanelView;

        public override UniTask Activate(HudScreenPayload data)
        {
            return UniTask.CompletedTask;
        }

        public override UniTask Open(NavigationItemOpenPayload payload)
        {
            return base.Open(payload);
        }
    }
}