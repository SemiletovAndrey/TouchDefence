using Cysharp.Threading.Tasks;
using Persistance.Features.Wallet;
using Template.Features.ScreenNavigator;
using UnityEngine;

namespace Gameplay.Features.Hud
{
    public class HudScreenView : AnimatedActivatableScreen<HudScreenPayload>, IHudView
    {
        [SerializeField] private WalletView _walletView;
        
        public IWalletView WalletView => _walletView;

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