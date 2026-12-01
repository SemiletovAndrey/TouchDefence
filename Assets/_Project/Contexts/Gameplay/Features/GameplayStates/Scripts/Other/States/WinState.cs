using Cysharp.Threading.Tasks;
using Gameplay.Features.StateMachine;
using Persistance.Features.EntityCore;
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
        private readonly IEntityWorld _entityWorld;

        public WinState(IInputProviderManager inputProviderManager,
            ILevelCompletionService levelCompletionService,
            IGameStateMachine gameStateMachine, IEntityWorld entityWorld) : base(inputProviderManager)
        {
            _levelCompletionService = levelCompletionService;
            _gameStateMachine = gameStateMachine;
            _entityWorld = entityWorld;
        }

        public override void Enter()
        {
            base.Enter();
            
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