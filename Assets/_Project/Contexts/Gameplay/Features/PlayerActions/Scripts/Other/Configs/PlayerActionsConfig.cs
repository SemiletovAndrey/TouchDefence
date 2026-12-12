using System;
using System.Collections.Generic;
using Template.Features.Config.Local;
using UnityEngine;

namespace Gameplay.Features.PlayerActions
{
    [CreateAssetMenu(fileName = "Config_PlayerActions", menuName = "SO/Gameplay/PlayerActionsConfig/IconContainer")]
    public class PlayerActionsConfig : BaseLocalFeatureConfig
    {
        [Serializable]
        private struct Entry
        {
            public PlayerActionType Type;
            public Sprite Icon;
        }

        [SerializeField] private List<Entry> _entries = new();

        public Sprite GetIcon(PlayerActionType type)
        {
            foreach (Entry entry in _entries)
                if (entry.Type == type)
                    return entry.Icon;

            throw new KeyNotFoundException($"No icon for player action {type}");
        }
    }
}