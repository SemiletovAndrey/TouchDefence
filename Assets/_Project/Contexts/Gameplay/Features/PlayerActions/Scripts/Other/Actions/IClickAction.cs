using UnityEngine;

namespace Gameplay.Features.PlayerActions
{
    public interface IClickAction
    {
        public void Execute(Vector3 worldPoint);
    }
}