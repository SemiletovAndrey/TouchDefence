using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Features.Stages
{
    [CreateAssetMenu(fileName = ("WaveStageConfig"), menuName = "SO/Gameplay/Stages/WaveStageConfig")]
    public class WaveStageConfig : StageConfig
    {
        [field: SerializeField] public float MinIntervalSpawn { get; private set; }
        [field: SerializeField] public float MaxIntervalSpawn { get; private set; }
        [field: SerializeField] public float SummaryTimeWave { get; private set; }

        [field: SerializeField] public float Radius { get; private set; }

        [field: SerializeField] public List<EnemyItemConfig> EnemyItemConfigs { get; private set; }
    }
}