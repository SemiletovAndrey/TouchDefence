using Persistance.Features.Wallet;

namespace Gameplay.Features.Hud
{
    public interface IHudView
    {
        public IWalletView WalletView { get; }
    }
}