using System;
using Persistance.Features.EntityCore;
using UnityEngine;

namespace Gameplay.Features.Stages
{
    [Serializable]
    public class EnemyItemConfig
    {
        [field: SerializeField] public EntityType EntityType { get; set; }
    }
}