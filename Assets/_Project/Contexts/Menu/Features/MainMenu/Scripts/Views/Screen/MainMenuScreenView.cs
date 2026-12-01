using System;
using Cysharp.Threading.Tasks;
using Persistance.Features.PlayerStats;
using Persistance.Features.User.Features.JsonUser;
using Persistance.Features.Wallet;
using Template.Features.DataStorage;
using Template.Features.ScreenNavigator;
using Template.Features.UIExtensions;
using Template.Features.UILoader;
using UnityEngine;
using Zenject;

namespace Menu.Features.MainMenu.Scripts
{
    public class MainMenuScreenView : AnimatedActivatableScreen<MainMenuScreenPayload>, IMainMenuView
    {
        [SerializeField] private UIButton _playButton;
        [SerializeField] private UIButton _openPopupButton;
        
        [SerializeField] private WalletView _walletView;
        [SerializeField] private PlayerStatsView _playerStatsView;
        
        private ILoadingSystem _loadingSystem;
        private IWalletService _walletService;
        private IPlayerStatsService _playerStatsService;
        private IDataProvider<PlayerData> _playerDataProvider;

        [Inject]
        private void Construct(ILoadingSystem loadingSystem, IWalletService walletService,
            IPlayerStatsService playerStatsService, IDataProvider<PlayerData> playerDataProvider)
        {
            _loadingSystem = loadingSystem;
            _walletService = walletService;
            _playerStatsService = playerStatsService;
            _playerDataProvider = playerDataProvider;
        }

        public event Action PlayClicked;
        public event Action OpenPopupClicked;
        
        public WalletView WalletView => _walletView;
        public PlayerStatsView PlayerStatsView => _playerStatsView;
        
        public override UniTask Activate(MainMenuScreenPayload data)
        {
            _playButton.AssignAction(OnPlayClicked);
            _openPopupButton.AssignAction(OnOpenPopupClicked);
            return UniTask.CompletedTask;
        }

        public override UniTask Open(NavigationItemOpenPayload payload)
        {
            _loadingSystem.Hide().Forget();
            return base.Open(payload);
        }

        public override UniTask Close(NavigationItemClosePayload payload)
        {
            _playButton.SetAvailability(false);
            return base.Close(payload);
        }

        private void OnPlayClicked()
        {
            PlayClicked?.Invoke();
        }

        private void OnOpenPopupClicked()
        {
            OpenPopupClicked?.Invoke();
        }

        [ContextMenu("Add money")]
        public void AddMoney()
        {
            _walletService.Add(CurrencyTypes.Gold, 10);

            _playerDataProvider.SaveAsync();
        }
        
        [ContextMenu("Add win")]
        public void AddWins()
        {
            _playerStatsService.AddWinsCount();
            _playerDataProvider.SaveAsync();
        }
    }
}