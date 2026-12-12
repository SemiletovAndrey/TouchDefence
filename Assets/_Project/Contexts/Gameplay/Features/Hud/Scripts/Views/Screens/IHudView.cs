using Gameplay.Features.EntityCore.Features.LifeCycle;
using Gameplay.Features.PlayerActions;
using Persistance.Features.Wallet;
using Template.Features.UIExtensions;

namespace Gameplay.Features.Hud
{
    public interface IHudView
    {
        public IWalletView WalletView { get; }
        public TextView StageTextView { get; }
        public IEntitiesHealthDisplay EntitiesHealthDisplay { get; }
        public IPlayerActionsPanelView PlayerActionsPanelView { get; }
    }
}