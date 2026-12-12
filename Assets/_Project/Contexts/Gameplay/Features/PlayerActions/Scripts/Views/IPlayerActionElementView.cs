using System;
using UnityEngine;

namespace Gameplay.Features.PlayerActions
{
    public interface IPlayerActionElementView
    {
        public event Action Clicked;

        public void SetIcon(Sprite icon);
        public void SetCost(Sprite currencyIcon, string text);
        public void HideCost();
        public void SetAffordable(bool affordable);
        public void Select(bool active);
    }
}