using Persistance.Features.EntityCore;
using UnityEngine;

namespace Gameplay.Features.DefenceBuilding
{
    [CreateAssetMenu(fileName = "MainCastleEntityConfig", menuName = "SO/Gameplay/Entities/MainCastleEntityConfig")]
    public class MainCastleEntityConfig : BaseEntityDataConfig
    {
        [field: Header("Health")]
        [field: SerializeField]
        public float MaxHealth { get; private set; } = 100f;
    }
}