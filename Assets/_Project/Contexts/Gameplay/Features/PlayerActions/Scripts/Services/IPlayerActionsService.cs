using System.Collections.Generic;
using Contexts.Scripts.Utilities.Reactive;

namespace Gameplay.Features.PlayerActions
{
    public interface IPlayerActionsService
    {
        public IReadOnlyVariable<IReadOnlyList<PlayerActionType>> Available { get; }
        public IReadOnlyVariable<PlayerActionType> Selected { get; }

        public void SetAvailable(object owner, params PlayerActionType[] types);
        public void Clear(object owner);
        public void Select(PlayerActionType type);
        public IPlayerAction Get(PlayerActionType type); 
    }
}