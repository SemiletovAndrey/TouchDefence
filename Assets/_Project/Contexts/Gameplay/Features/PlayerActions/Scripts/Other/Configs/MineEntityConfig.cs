using Persistance.Features.EntityCore;
using UnityEngine;

namespace Gameplay.Features.PlayerActions
{
    [CreateAssetMenu(fileName = "MineEntityConfig", menuName = "SO/Gameplay/Entities/MineEntityConfig")]
    public class MineEntityConfig : BaseEntityDataConfig
    {
        [field: Header("Shop")]
        [field: SerializeField]
        public int Cost { get; private set; } = 50;

        [field: Header("Explosion")]
        [field: SerializeField]
        public float SplashRadius { get; private set; } = 5f;

        [field: SerializeField] public float SplashDamage { get; private set; } = 50f;

        [field: Header("Timing")]
        [field: SerializeField]
        public float AttackDelayTime { get; private set; } = 0.1f;

        [field: SerializeField] public float AttackProcessTime { get; private set; } = 0.5f;
        
        [field: Header("Placement")]
        [field: SerializeField] public float PlacementRadius { get; private set; } = 1f;
    }
}