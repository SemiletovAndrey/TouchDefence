using Template.Features.Config.Local;

namespace Persistance.Features.LevelProgression
{
    public class CurrentLevelService : ICurrentLevelService
    {
        private readonly ILevelSelectionService _levelSelectionService;
        private readonly ILocalConfigService _localConfigService;

        public CurrentLevelService(ILevelSelectionService levelSelectionService,
            ILocalConfigService localConfigService)
        {
            _levelSelectionService = levelSelectionService;
            _localConfigService = localConfigService;
        }

        public int Level => _levelSelectionService.Level;

        public LevelConfig Config =>
            _localConfigService.GetConfig<LevelsListConfig>().GetBy(_levelSelectionService.Level);
    }
}