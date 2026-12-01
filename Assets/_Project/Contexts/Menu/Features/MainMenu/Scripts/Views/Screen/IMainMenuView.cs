using System;
using Persistance.Features.PlayerStats;
using Persistance.Features.Wallet;

namespace Menu.Features.MainMenu.Scripts
{
    public interface IMainMenuView
    {
        public WalletView WalletView { get; }
        public PlayerStatsView PlayerStatsView { get; }
        
        public event Action PlayClicked;
        public event Action OpenPopupClicked;
    }
}