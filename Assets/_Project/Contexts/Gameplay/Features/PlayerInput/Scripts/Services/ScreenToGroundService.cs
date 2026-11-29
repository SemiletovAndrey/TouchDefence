using UnityEngine;

namespace Gameplay.Features.PlayerInput
{
    public class ScreenToGroundService : IScreenToGroundService
    {
        private readonly Camera _camera;
        
        private readonly Plane _ground = new Plane(Vector3.up, Vector3.zero);
        
        public ScreenToGroundService(Camera camera)
        {
            _camera = camera;
        }
        
        public bool TryGetGroundPoint(Vector2 screenPosition, out Vector3 groundPoint)
        {
            Ray ray = _camera.ScreenPointToRay(screenPosition);

            if (_ground.Raycast(ray, out float distance))
            {
                groundPoint = ray.GetPoint(distance);
                return true;
            }

            groundPoint = default;
            return false;
        }
    }
}