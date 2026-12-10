using Contexts.Scripts.Utilities.Reactive;
using Gameplay.Features.PlayerInput;
using Gameplay.Features.StateMachine;
using Template.Features.NewInputFeature;
using UnityEngine;

namespace Gameplay.Features.GameplayStates
{
    public class PreparationState : State, IUpdatableState, IDisplayableState, ITimedState
    {
        private readonly IInputProviderManager _inputProviderManager;

        private const float Duration = 3f;

        private readonly ReactiveVariable<float> _timeLeft = new ReactiveVariable<float>();
        private float _time;

        public string DisplayName => "Preparation";
        public IReadOnlyVariable<float> TimeLeft => _timeLeft;
        public bool IsOver => _time >= Duration;

        public PreparationState(IInputProviderManager inputProviderManager)
        {
            _inputProviderManager = inputProviderManager;
        }

        public override void Enter()
        {
            base.Enter();

            _time = 0f;
            _timeLeft.Value = Duration;

            _inputProviderManager.EnableProvider<DefenseInputProvider>();
        }

        public void Update(float deltaTime)
        {
            _time += deltaTime;
            _timeLeft.Value = Mathf.Max(0f, Duration - _time);
        }
    }
}