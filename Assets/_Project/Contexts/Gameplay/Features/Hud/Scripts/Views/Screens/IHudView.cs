using Persistance.Features.Wallet;
using Template.Features.UIExtensions;

namespace Gameplay.Features.Hud
{
    public interface IHudView
    {
        public IWalletView WalletView { get; }
        public TextView StageTextView { get; }
    }
}