using Gameplay.Features.DefenceBuilding;
using Gameplay.Features.LifeCycle;
using Gameplay.Features.Stages;
using Gameplay.Scripts;
using Persistance.Features.EntityCore;
using Persistance.Features.LevelProgression;
using Persistance.Features.User.Features.JsonUser;
using Template.Features.DataStorage;
using Template.Features.GameStateMachine;
using Template.Features.NewInputFeature;
using Template.Scripts.Utils;

namespace Gameplay.Features.GameplayStates
{
    public class GameplayStatesFactory : IGameplayStatesFactory
    {
        private const float RestDuration = 10f;

        private readonly IStageProviderService _stageProviderService;
        private readonly IDefenseTargetService _defenseTargetService;
        private readonly ILevelProgressionService _levelProgressionService;
        private readonly ILevelSelectionService _levelSelectionService;
        private readonly IDataProvider<PlayerData> _dataProvider;
        private readonly IGameStateMachine _gameStateMachine;
        private readonly IInputProviderManager _inputProviderManager;

        public GameplayStatesFactory(IStageProviderService stageProviderService,
            IDefenseTargetService defenseTargetService,
            ILevelProgressionService levelProgressionService,
            ILevelSelectionService levelSelectionService,
            IDataProvider<PlayerData> dataProvider,
            IGameStateMachine gameStateMachine,
            IInputProviderManager inputProviderManager)
        {
            _stageProviderService = stageProviderService;
            _defenseTargetService = defenseTargetService;
            _levelProgressionService = levelProgressionService;
            _levelSelectionService = levelSelectionService;
            _dataProvider = dataProvider;
            _gameStateMachine = gameStateMachine;
            _inputProviderManager = inputProviderManager;
        }

        public RestState CreateRestState()
        {
            return new RestState(RestDuration);
        }
        
        public PreparationState CreatePreparationState()
        {
            return new PreparationState(_inputProviderManager);
        }

        public StageProcessState CreateStageProcessState()
        {
            return new StageProcessState(_stageProviderService);
        }

        public WinState CreateWinState()
        {
            return new WinState(_inputProviderManager, _levelProgressionService, _levelSelectionService, _dataProvider,
                _gameStateMachine);
        }

        public DefeatState CreateDefeatState()
        {
            return new DefeatState(_inputProviderManager, _gameStateMachine);
        }

        public GameplayStateMachine CreateGameplayStateMachine()
        {
            GameplayStateMachine coreLoopState = CreateCoreLoopState();

            DefeatState defeatState = CreateDefeatState();
            WinState winState = CreateWinState();
            
            ICompositeCondition coreLoopToDefeatStateCondition = new CompositeCondition()
                .Add(new FuncCondition(() =>
                {
                    Entity building = _defenseTargetService.Building;
                    return building != null && building.Get<IsDead>().Value;
                }));
            
            ICompositeCondition coreLoopToWinStateCondition = new CompositeCondition()
                .Add(new FuncCondition(() => _stageProviderService.CurrentStageResult.Value == StageResults.Completed))
                .Add(new FuncCondition(() => _stageProviderService.HasNextStage() == false));

            GameplayStateMachine gameplayCycle = new GameplayStateMachine();

            gameplayCycle.AddState(coreLoopState);
            gameplayCycle.AddState(defeatState);
            gameplayCycle.AddState(winState);
            
            gameplayCycle.AddTransition(coreLoopState, defeatState, coreLoopToDefeatStateCondition);
            gameplayCycle.AddTransition(coreLoopState, winState, coreLoopToWinStateCondition);

            return gameplayCycle;
        }

        public GameplayStateMachine CreateCoreLoopState()
        {
            PreparationState preparationState = CreatePreparationState();
            StageProcessState stageProcessState = CreateStageProcessState();
            RestState restState = CreateRestState();

            ICompositeCondition preparationToStageCondition = new CompositeCondition()
                .Add(new FuncCondition(() => preparationState.IsOver));

            ICompositeCondition stageToRestCondition = new CompositeCondition()
                .Add(new FuncCondition(() => _stageProviderService.CurrentStageResult.Value == StageResults.Completed))
                .Add(new FuncCondition(() => _stageProviderService.HasNextStage()));
            
            ICompositeCondition restToStageCondition = new CompositeCondition()
                .Add(new FuncCondition(() => restState.IsOver))
                .Add(new FuncCondition(() => _stageProviderService.HasNextStage()));

            GameplayStateMachine coreLoopState = new GameplayStateMachine();

            coreLoopState.AddState(preparationState);
            coreLoopState.AddState(stageProcessState);
            coreLoopState.AddState(restState);

            coreLoopState.AddTransition(preparationState, stageProcessState, preparationToStageCondition);
            coreLoopState.AddTransition(stageProcessState, restState, stageToRestCondition);
            coreLoopState.AddTransition(restState, stageProcessState, restToStageCondition);

            return coreLoopState;
        }
    }
}