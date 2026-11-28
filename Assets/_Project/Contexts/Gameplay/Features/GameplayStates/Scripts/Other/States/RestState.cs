using Gameplay.Features.StateMachine;

namespace Gameplay.Features.GameplayStates
{
    public class RestState : State, IUpdatableState
    {
        private readonly float _duration;
        private float _time;

        public RestState(float duration)
        {
            _duration = duration;
        }

        public bool IsOver => _time >= _duration;

        public override void Enter()
        {
            base.Enter();

            _time = 0f;
            // TODO: переключить ввод на установку мин
        }

        public void Update(float deltaTime)
        {
            _time += deltaTime;
        }

        public override void Exit()
        {
            base.Exit();

            // TODO: вернуть ввод на взрывы
        }
    }
}