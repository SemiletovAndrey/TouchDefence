using Gameplay.Features.DefenceBuilding;
using Gameplay.Features.LifeCycle;
using Gameplay.Features.PlayerActions;
using Gameplay.Features.Stages;
using Persistance.Features.EntityCore;
using Persistance.Features.LevelProgression;
using Template.Features.GameStateMachine;
using Template.Features.NewInputFeature;
using Template.Features.Popups;
using Template.Scripts.Utils;

namespace Gameplay.Features.GameplayStates
{
    public class GameplayStatesFactory : IGameplayStatesFactory
    {
        private readonly IStageProviderService _stageProviderService;
        private readonly IDefenseTargetService _defenseTargetService;
        private readonly ICurrentLevelService _currentLevel;
        private readonly ILevelCompletionService _levelCompletionService;
        private readonly IGameStateMachine _gameStateMachine;
        private readonly IInputProviderManager _inputProviderManager;
        private readonly IClickRouter _clickRouter;
        private readonly IPopupSystem _popupSystem;
        private readonly ExplosionClickAction _explosionClickAction;
        private readonly PlaceMineClickAction _placeMineClickAction;

        public GameplayStatesFactory(IStageProviderService stageProviderService,
            IDefenseTargetService defenseTargetService,
            ICurrentLevelService currentLevel,
            ILevelCompletionService levelCompletionService,
            IGameStateMachine gameStateMachine,
            IInputProviderManager inputProviderManager,
            IClickRouter clickRouter,
            ExplosionClickAction explosionClickAction,
            PlaceMineClickAction placeMineClickAction, IPopupSystem popupSystem)
        {
            _stageProviderService = stageProviderService;
            _defenseTargetService = defenseTargetService;
            _currentLevel = currentLevel;
            _levelCompletionService = levelCompletionService;
            _gameStateMachine = gameStateMachine;
            _inputProviderManager = inputProviderManager;
            _clickRouter = clickRouter;
            _explosionClickAction = explosionClickAction;
            _placeMineClickAction = placeMineClickAction;
            _popupSystem = popupSystem;
        }

        public RestState CreateRestState()
        {
            return new RestState(_currentLevel.Config.RestDuration, _clickRouter, _placeMineClickAction);
        }

        public PreparationState CreatePreparationState()
        {
            return new PreparationState(_inputProviderManager);
        }

        public StageProcessState CreateStageProcessState()
        {
            return new StageProcessState(_stageProviderService, _clickRouter, _explosionClickAction);
        }

        public WinState CreateWinState()
        {
            return new WinState(_inputProviderManager, _levelCompletionService, _popupSystem);
        }

        public DefeatState CreateDefeatState()
        {
            return new DefeatState(_inputProviderManager, _popupSystem);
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