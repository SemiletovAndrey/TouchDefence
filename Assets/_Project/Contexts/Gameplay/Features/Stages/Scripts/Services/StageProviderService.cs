using System;
using Contexts.Scripts.Utilities.Reactive;
using Gameplay.Features.GameplayStates;
using Persistance.Features.LevelProgression;
using Template.Features.Config.Local;

namespace Gameplay.Features.Stages
{
    public class StageProviderService : IStageProviderService, IDisposable
    {
        private ReactiveVariable<int> _currentStageNumber = new ReactiveVariable<int>();

        private ReactiveVariable<StageResults> _currentStageResult =
            new ReactiveVariable<StageResults>(StageResults.Uncompleted);

        private LevelConfig _levelConfig;

        private IStagesFactory _stagesFactory;

        private IStage _currentStage;

        private IDisposable _stageEndedDisposable;

        public StageProviderService(ILevelSelectionService levelSelectionService, IStagesFactory stagesFactory,
            ILocalConfigService localConfigService)
        {
            _stagesFactory = stagesFactory;
            _levelConfig = localConfigService.GetConfig<LevelsListConfig>().GetBy(levelSelectionService.Level);
        }

        public IReadOnlyVariable<int> CurrentStageNumber => _currentStageNumber;
        public IReadOnlyVariable<StageResults> CurrentStageResult => _currentStageResult;
        public int StagesCount => _levelConfig.StageConfigs.Count;

        public bool HasNextStage() => CurrentStageNumber.Value < StagesCount;

        public void Dispose()
        {
            CleanupCurrent();
        }

        public void SwitchToNextStage()
        {
            if (HasNextStage() == false)
                throw new ArgumentException("Does not have next stage");

            CleanupCurrent();

            _currentStageNumber.Value++;
            _currentStageResult.Value = StageResults.Uncompleted;

            _currentStage = _stagesFactory.Create(_levelConfig.StageConfigs[_currentStageNumber.Value - 1]);
        }

        public void StartCurrent()
        {
            _stageEndedDisposable?.Dispose();
            _stageEndedDisposable = _currentStage.CompletedEvent.Subscribe(OnStageCompleted);

            _currentStage.Start();
        }

        public void UpdateCurrent(float deltaTime)
        {
            if (_currentStage == null || _currentStageResult.Value == StageResults.Completed)
                return;

            _currentStage.Update(deltaTime);
        }

        public void CleanupCurrent()
        {
            _stageEndedDisposable?.Dispose();
            _stageEndedDisposable = null;

            if (_currentStage == null)
                return;

            _currentStage.Cleanup();
            _currentStage.Dispose();
            _currentStage = null;
        }

        private void OnStageCompleted()
        {
            _currentStageResult.Value = StageResults.Completed;
        }
    }
}