using Cysharp.Threading.Tasks;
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

        public LevelCompletionService(ICurrentLevelService currentLevel,
            ILevelProgressionService levelProgressionService,
            IWalletService walletService,
            IDataProvider<PlayerData> dataProvider)
        {
            _currentLevel = currentLevel;
            _levelProgressionService = levelProgressionService;
            _walletService = walletService;
            _dataProvider = dataProvider;
        }

        public async UniTask CompleteAsync()
        {
            _levelProgressionService.AddLevelToCompleted(_currentLevel.Level);
            _walletService.Add(CurrencyTypes.Gold, _currentLevel.Config.WinRewardGold);

            await _dataProvider.SaveAsync();
        }
    }
}