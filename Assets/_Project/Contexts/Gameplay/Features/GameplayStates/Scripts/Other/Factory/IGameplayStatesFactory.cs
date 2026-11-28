namespace Gameplay.Features.GameplayStates
{
    public interface IGameplayStatesFactory
    {
        public StageProcessState CreateStageProcessState();
        public WinState CreateWinState();
        public DefeatState CreateDefeatState();
        public GameplayStateMachine CreateGameplayStateMachine();
        public GameplayStateMachine CreateCoreLoopState();
        RestState CreateRestState();
        PreparationState CreatePreparationState();
    }
}