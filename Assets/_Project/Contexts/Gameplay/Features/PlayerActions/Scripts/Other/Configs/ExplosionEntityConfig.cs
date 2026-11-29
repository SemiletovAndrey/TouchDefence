using Persistance.Features.EntityCore;
using UnityEngine;

namespace Gameplay.Features.PlayerActions
{
    [CreateAssetMenu(fileName = "ExplosionEntityConfig", menuName = "SO/Gameplay/Entities/ExplosionEntityConfig")]
    public class ExplosionEntityConfig : BaseEntityDataConfig
    {
        [field: Header("Damage")]
        [field: SerializeField]
        public float Radius { get; private set; } = 5f;

        [field: SerializeField] public float Damage { get; private set; } = 50f;

        [field: Header("Timing")]
        [field: SerializeField]
        public float AttackDelayTime { get; private set; } = 0f;

        [field: SerializeField] public float AttackProcessTime { get; private set; } = 0.5f;
    }
}