using Contexts.Scripts.Utilities.Reactive;

namespace Gameplay.Features.DefenceBuilding
{
    public class IsMainBuilding : ReactiveVariable<bool>
    {
        public IsMainBuilding() { }

        public IsMainBuilding(bool value) : base(value) { }
    }
}