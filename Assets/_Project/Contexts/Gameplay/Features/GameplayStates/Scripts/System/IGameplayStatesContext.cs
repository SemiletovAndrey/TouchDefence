using Contexts.Scripts.Utilities.Reactive;
using Gameplay.Features.StateMachine;

namespace Gameplay.Features.GameplayStates
{
    public interface IGameplayStatesContext
    {
        public IReadOnlyVariable<IState> ActiveLeaf { get; }
        public void Run();
        public void Update(float deltaTime);
    }
}