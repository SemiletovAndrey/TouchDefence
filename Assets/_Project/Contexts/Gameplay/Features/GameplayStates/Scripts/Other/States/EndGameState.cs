using Gameplay.Features.PlayerInput;
using Gameplay.Features.StateMachine;
using Template.Features.NewInputFeature;

namespace Gameplay.Features.GameplayStates
{
    public abstract class EndGameState : State
    {
        private readonly IInputProviderManager _inputProviderManager;

        protected EndGameState(IInputProviderManager inputProviderManager)
        {
            _inputProviderManager = inputProviderManager;
        }

        public override void Enter()
        {
            base.Enter();
            _inputProviderManager.GetProvider<DefenseInputProvider>().Disable();
        }

        public override void Exit()
        {
            _inputProviderManager.GetProvider<DefenseInputProvider>().Enable();
        }
    }
}