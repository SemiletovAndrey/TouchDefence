using Contexts.Scripts.Utilities.Reactive;

namespace Gameplay.Features.StateMachine
{
    public interface ITimedState
    {
        public IReadOnlyVariable<float> TimeLeft { get; }
    }
}