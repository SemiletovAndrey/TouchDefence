using UnityEngine;

namespace Contexts.Scripts.Utilities
{
    public class Layers
    {
        public static readonly int MainBuilding = LayerMask.NameToLayer("MainBuilding");
        public static readonly LayerMask MainBuildingMask = 1 << MainBuilding;
        
        public static readonly int Enemies = LayerMask.NameToLayer("Enemies");
        public static readonly LayerMask EnemiesMask = 1 << Enemies;
    }
}