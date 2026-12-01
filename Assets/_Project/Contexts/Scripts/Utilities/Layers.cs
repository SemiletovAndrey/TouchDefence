using UnityEngine;

namespace Contexts.Scripts.Utilities
{
    public class Layers
    {
        public static readonly int MainBuilding = LayerMask.NameToLayer("MainBuilding");
        public static readonly LayerMask MainBuildingMask = 1 << MainBuilding;
        
        public static readonly int Enemies = LayerMask.NameToLayer("Enemies");
        public static readonly LayerMask EnemiesMask = 1 << Enemies;
        
        public static readonly int Environment = LayerMask.NameToLayer("Environment");
        public static readonly LayerMask EnvironmentMask = 1 << Environment;

        public static readonly int Projectile = LayerMask.NameToLayer("Projectile");
        public static readonly LayerMask ProjectileMask = 1 << Projectile;
    }
}