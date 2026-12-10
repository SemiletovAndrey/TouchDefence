using Contexts.Scripts.Utilities.Reactive;

namespace Gameplay.Features.StateMachine
{
    public interface IActiveLeafProvider
    {
        public IReadOnlyVariable<IState> ActiveLeaf { get; }
    }
}