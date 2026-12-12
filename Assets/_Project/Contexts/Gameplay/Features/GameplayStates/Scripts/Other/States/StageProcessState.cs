using Gameplay.Features.PlayerActions;
using Gameplay.Features.Stages;
using Gameplay.Features.StateMachine;
using UnityEngine;

namespace Gameplay.Features.GameplayStates
{
    public class StageProcessState : State, IUpdatableState
    {
        private readonly IStageProviderService _stageProviderService;
        private readonly IPlayerActionsService _playerActionsService;

        public StageProcessState(IStageProviderService stageProviderService, IPlayerActionsService playerActionsService)
        {
            _stageProviderService = stageProviderService;
            _playerActionsService = playerActionsService;
        }

        public override void Enter()
        {
            base.Enter();
            
            _stageProviderService.SwitchToNextStage();
            _stageProviderService.StartCurrent();
            
            _playerActionsService.SetAvailable(this, PlayerActionType.Explosion);
        }

        public void Update(float deltaTime)
        {
            _stageProviderService.UpdateCurrent(deltaTime);
        }

        public override void Exit()
        {
            base.Exit();
            
            _stageProviderService.CleanupCurrent();
            
            _playerActionsService.Clear(this);
        }
    }
}