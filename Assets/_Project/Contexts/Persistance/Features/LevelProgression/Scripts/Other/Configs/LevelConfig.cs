using System.Collections.Generic;
using Gameplay.Features.DefenceBuilding;
using Gameplay.Features.Stages;
using Template.Features.Config.Local;
using UnityEngine;

namespace Persistance.Features.LevelProgression
{
    [CreateAssetMenu(fileName = "LevelConfig", menuName = "SO/Persistence/LevelProgression/LevelConfig")]
    public class LevelConfig : BaseLocalFeatureConfig
    {
        [SerializeField] private List<StageConfig> _stageConfigs;

        [field: Header("Castle")]
        [field: SerializeField] public MainCastleEntityConfig MainCastleEntityConfig { get; private set; }

        [field: Header("Flow")]
        [field: Tooltip("Отдых между волнами, секунды.")]
        [field: SerializeField] public float RestDuration { get; private set; } = 10f;

        [field: Header("Rewards")]
        [field: SerializeField] public int WinRewardGold { get; private set; } = 100;
        
        public IReadOnlyList<StageConfig> StageConfigs => _stageConfigs;
    }
}