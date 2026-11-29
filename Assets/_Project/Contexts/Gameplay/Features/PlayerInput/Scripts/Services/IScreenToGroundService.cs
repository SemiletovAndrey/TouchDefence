using UnityEngine;

namespace Gameplay.Features.PlayerInput
{
    public interface IScreenToGroundService
    {
        public bool TryGetGroundPoint(Vector2 screenPosition, out Vector3 groundPoint);
    }
}