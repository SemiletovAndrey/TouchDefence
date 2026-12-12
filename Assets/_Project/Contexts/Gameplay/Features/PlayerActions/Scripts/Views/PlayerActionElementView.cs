using System;
using Template.Features.UIExtensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.Features.PlayerActions
{
    public class PlayerActionElementView : MonoBehaviour, IView, IPlayerActionElementView
    {
        [SerializeField] private UIButton _button;
        [SerializeField] private Image _playerActionIcon;
        [SerializeField] private Image _selectedImage;
        [SerializeField] private Image _playerActionCurrencyIcon;
        [SerializeField] private TextMeshProUGUI _playerActionCostText;
        
        public event Action Clicked;
        
        private void Awake() => _button.AssignAction(() => Clicked?.Invoke());

        public void Select(bool active)
        {
            _selectedImage.enabled = active;
        }

        public void SetIcon(Sprite icon)
        {
            _playerActionIcon.sprite = icon;
        }

        public void SetCost(Sprite currencyIcon, string text)
        {
            _playerActionCurrencyIcon.sprite = currencyIcon;
            _playerActionCostText.text = text;
            SetCostVisible(true);
        }
        
        public void HideCost() => SetCostVisible(false);

        public void SetAffordable(bool affordable)
        {
            Color color = affordable ? Color.white : new Color(1f, 1f, 1f, 0.4f);
            _playerActionIcon.color = color;
            _playerActionCostText.color = affordable ? Color.white : Color.red;
        }
        
        public void SetActiveCurrencyIcon(bool active)
        {
            _playerActionCurrencyIcon.enabled = active;
            _playerActionCostText.enabled = active;
        }
        
        public void ResetView()
        {
            Select(false);
            HideCost();
            SetAffordable(true);
        }

        private void SetCostVisible(bool visible)
        {
            _playerActionCurrencyIcon.enabled = visible;
            _playerActionCostText.enabled = visible;
        }
    }
}