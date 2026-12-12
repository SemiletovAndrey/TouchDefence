using System;
using System.Collections.Generic;
using System.Linq;
using Contexts.Scripts.Utilities.Reactive;

namespace Gameplay.Features.PlayerActions
{
    public class PlayerActionsService : IPlayerActionsService
    {
        private readonly IClickRouter _router;
        private readonly Dictionary<PlayerActionType, IPlayerAction> _actions;

        private readonly ReactiveVariable<IReadOnlyList<PlayerActionType>> _available =
            new(Array.Empty<PlayerActionType>());
        private readonly ReactiveVariable<PlayerActionType> _selected = new(PlayerActionType.None);

        private object _owner;

        public PlayerActionsService(IClickRouter router, List<IPlayerAction> actions)
        {
            _router = router;
            _actions = actions.ToDictionary(a => a.Type);
        }

        public IReadOnlyVariable<IReadOnlyList<PlayerActionType>> Available => _available;
        public IReadOnlyVariable<PlayerActionType> Selected => _selected;

        public void SetAvailable(object owner, params PlayerActionType[] types)
        {
            _owner = owner;
            _available.Value = types;

            PlayerActionType next = types.Contains(_selected.Value) ? _selected.Value
                : types.Length == 1 ? types[0]
                : PlayerActionType.None;

            Apply(next);
        }

        public void Clear(object owner)
        {
            if (_owner != owner)
                return;

            _owner = null;
            _available.Value = Array.Empty<PlayerActionType>();
            Apply(PlayerActionType.None);
        }

        public void Select(PlayerActionType type)
        {
            if (type != PlayerActionType.None && !_available.Value.Contains(type))
                return;

            Apply(type);
        }

        public IPlayerAction Get(PlayerActionType type) => _actions[type];

        private void Apply(PlayerActionType type)
        {
            _selected.Value = type;
            _router.SetAction(type == PlayerActionType.None ? null : _actions[type]);
        }
    }
}