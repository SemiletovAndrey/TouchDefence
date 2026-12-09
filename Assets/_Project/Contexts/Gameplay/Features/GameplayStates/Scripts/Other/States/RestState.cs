using Gameplay.Features.PlayerActions;
using Gameplay.Features.StateMachine;
using UnityEngine;

namespace Gameplay.Features.GameplayStates
{
    public class RestState : State, IUpdatableState
    {
        private readonly float _duration;
        private float _time;
        
        private readonly IClickRouter _clickRouter;
        private readonly PlaceMineClickAction _placeMineClickAction;

        public RestState(float duration, IClickRouter clickRouter, PlaceMineClickAction placeMineClickAction)
        {
            _duration = duration;
            _clickRouter = clickRouter;
            _placeMineClickAction = placeMineClickAction;
        }

        public bool IsOver => _time >= _duration;

        public override void Enter()
        {
            base.Enter();
            
            Debug.Log($"ENTER Rest STAGE");

            _time = 0f;
            _clickRouter.SetAction(_placeMineClickAction);
        }

        public void Update(float deltaTime)
        {
            _time += deltaTime;
        }

        public override void Exit()
        {
            base.Exit();

            _clickRouter.ClearAction(_placeMineClickAction);
        }
    }
}