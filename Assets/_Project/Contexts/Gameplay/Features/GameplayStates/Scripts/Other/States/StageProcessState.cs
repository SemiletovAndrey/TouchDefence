using Gameplay.Features.PlayerActions;
using Gameplay.Features.Stages;
using Gameplay.Features.StateMachine;
using UnityEngine;

namespace Gameplay.Features.GameplayStates
{
    public class StageProcessState : State, IUpdatableState
    {
        private readonly IStageProviderService _stageProviderService;
        private readonly IClickRouter _clickRouter;
        private readonly ExplosionClickAction _explosionClickAction;

        public StageProcessState(IStageProviderService stageProviderService, IClickRouter clickRouter, ExplosionClickAction explosionClickAction)
        {
            _stageProviderService = stageProviderService;
            _clickRouter = clickRouter;
            _explosionClickAction = explosionClickAction;
        }

        public override void Enter()
        {
            base.Enter();
            
            Debug.Log($"ENTER StageProcessState");
            
            _stageProviderService.SwitchToNextStage();
            _stageProviderService.StartCurrent();
            
            _clickRouter.SetAction(_explosionClickAction);
        }

        public void Update(float deltaTime)
        {
            _stageProviderService.UpdateCurrent(deltaTime);
        }

        public override void Exit()
        {
            base.Exit();
            
            _stageProviderService.CleanupCurrent();
        }
    }
}