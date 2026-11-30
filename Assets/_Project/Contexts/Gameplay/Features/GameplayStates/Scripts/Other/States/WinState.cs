using Cysharp.Threading.Tasks;
using Gameplay.Features.StateMachine;
using Persistance.Features.LevelProgression;
using Template.Features.GameStateMachine;
using Template.Features.NewInputFeature;
using UnityEngine;

namespace Gameplay.Features.GameplayStates
{
    public class WinState : EndGameState, IUpdatableState
    {
        private readonly ILevelCompletionService _levelCompletionService;
        private readonly IGameStateMachine _gameStateMachine;

        public WinState(IInputProviderManager inputProviderManager,
            ILevelCompletionService levelCompletionService,
            IGameStateMachine gameStateMachine) : base(inputProviderManager)
        {
            _levelCompletionService = levelCompletionService;
            _gameStateMachine = gameStateMachine;
        }

        public override void Enter()
        {
            base.Enter();

            Debug.Log("WIN");

            _levelCompletionService.CompleteAsync().Forget();

            ResetToMenu().Forget();
        }

        public void Update(float deltaTime)
        {
        }

        private async UniTask ResetToMenu()
        {
            await UniTask.WaitForSeconds(5);
            _gameStateMachine.Enter<MenuState>();
        }
    }
}