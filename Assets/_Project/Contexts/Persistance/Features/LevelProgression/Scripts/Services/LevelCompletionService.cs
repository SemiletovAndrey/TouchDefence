using Cysharp.Threading.Tasks;
using Persistance.Features.PlayerStats;
using Persistance.Features.User.Features.JsonUser;
using Persistance.Features.Wallet;
using Template.Features.DataStorage;

namespace Persistance.Features.LevelProgression
{
    public class LevelCompletionService : ILevelCompletionService
    {
        private readonly ICurrentLevelService _currentLevel;
        private readonly ILevelProgressionService _levelProgressionService;
        private readonly IWalletService _walletService;
        private readonly IDataProvider<PlayerData> _dataProvider;
        private readonly IPlayerStatsService _playerStatsService;

        public LevelCompletionService(ICurrentLevelService currentLevel,
            ILevelProgressionService levelProgressionService,
            IWalletService walletService,
            IDataProvider<PlayerData> dataProvider, IPlayerStatsService playerStatsService)
        {
            _currentLevel = currentLevel;
            _levelProgressionService = levelProgressionService;
            _walletService = walletService;
            _dataProvider = dataProvider;
            _playerStatsService = playerStatsService;
        }

        public async UniTask CompleteAsync()
        {
            _levelProgressionService.AddLevelToCompleted(_currentLevel.Level);
            _walletService.Add(CurrencyTypes.Gold, _currentLevel.Config.WinRewardGold);
            _playerStatsService.AddWinsCount();

            await _dataProvider.SaveAsync();
        }
    }
}