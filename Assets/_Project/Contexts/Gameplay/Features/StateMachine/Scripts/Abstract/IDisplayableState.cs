namespace Gameplay.Features.StateMachine
{
    public interface IDisplayableState: IState
    {
        public string DisplayName { get; }
    }
}