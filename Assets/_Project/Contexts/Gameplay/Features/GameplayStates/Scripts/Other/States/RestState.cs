using Contexts.Scripts.Utilities.Reactive;
using Gameplay.Features.PlayerActions;
using Gameplay.Features.StateMachine;
using UnityEngine;

namespace Gameplay.Features.GameplayStates
{
    public class RestState : State, IUpdatableState, IDisplayableState, ITimedState
    {
        private readonly float _duration;
        private float _time;
        private readonly ReactiveVariable<float> _timeLeft = new ReactiveVariable<float>();

        private readonly IClickRouter _clickRouter;
        private readonly PlaceMineClickAction _placeMineClickAction;

        public string DisplayName => "Rest";

        public RestState(float duration, IClickRouter clickRouter, PlaceMineClickAction placeMineClickAction)
        {
            _duration = duration;
            _clickRouter = clickRouter;
            _placeMineClickAction = placeMineClickAction;
        }

        public bool IsOver => _time >= _duration;
        public IReadOnlyVariable<float> TimeLeft => _timeLeft;

        public override void Enter()
        {
            base.Enter();

            Debug.Log($"ENTER Rest STAGE");

            _time = 0f;
            _timeLeft.Value = _duration;
            _clickRouter.SetAction(_placeMineClickAction);
        }

        public void Update(float deltaTime)
        {
            _time += deltaTime;
            _timeLeft.Value = Mathf.Max(0f, _duration - _time);
        }

        public override void Exit()
        {
            base.Exit();

            _clickRouter.ClearAction(_placeMineClickAction);
        }
    }
}