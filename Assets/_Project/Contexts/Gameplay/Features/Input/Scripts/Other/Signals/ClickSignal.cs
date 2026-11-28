using Template.Features.NewInputFeature;
using UnityEngine;

namespace Gameplay.Features.Input
{
    public readonly struct ClickSignal : IInputSignal
    {
        public readonly Vector2 ScreenPosition;

        public ClickSignal(Vector2 screenPosition)
        {
            ScreenPosition = screenPosition;
        }
    }
}