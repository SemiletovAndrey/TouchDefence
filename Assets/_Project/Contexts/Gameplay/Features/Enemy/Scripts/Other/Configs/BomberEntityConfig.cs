using Persistance.Features.EntityCore;
using UnityEngine;

namespace Gameplay.Features.Enemy
{
    [CreateAssetMenu(fileName = "BomberEntityConfig", menuName = "SO/Gameplay/Entities/BomberEntityConfig")]
    public class BomberEntityConfig: BaseEntityDataConfig
    {
        [field: Header("Movement")]
        [field: SerializeField] public float MoveSpeed { get; private set; } = 5f;
        [field: SerializeField] public float RotationSpeed { get; private set; } = 900f;

        [field: Header("Health")]
        [field: SerializeField] public float MaxHealth { get; private set; } = 1f;
        [field: SerializeField] public float DeathProcessTime { get; private set; } = 1f;

        [field: Header("Explosion")]
        [field: SerializeField] public float ExplodeDistance { get; private set; } = 2f;
        [field: SerializeField] public float AttackDelayTime { get; private set; } = 1f;
        [field: SerializeField] public float AttackProcessTime { get; private set; } = 1.5f;
        [field: SerializeField] public float SplashDamage { get; private set; } = 50f;
        [field: SerializeField] public float SplashRadius { get; private set; } = 5f;
    }
}