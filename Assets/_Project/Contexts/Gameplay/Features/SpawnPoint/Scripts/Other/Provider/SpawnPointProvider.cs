using UnityEngine;

namespace Gameplay.Features.SpawnPoint
{
    public static class SpawnPointProvider
    {
        public static Vector3 GetPointOnRing(float radius, Vector3 center)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            Vector3 direction = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
            return center + direction * radius;
        }
    }
}