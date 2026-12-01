using System;
using Gameplay.Features.PlayerInput;
using Template.Features.NewInputFeature;
using UnityEngine;

namespace Gameplay.Features.PlayerActions
{
    public class ClickRouter : IClickRouter, IDisposable
    {
        private readonly IInputBus _inputBus;
        private readonly IScreenToGroundService _screenToGroundService;
        
        private IClickAction _clickAction;

        public ClickRouter(IInputBus inputBus, IScreenToGroundService screenToGroundService)
        {
            _inputBus = inputBus;
            _screenToGroundService = screenToGroundService;
        }

        public void Init()
        {
            _inputBus.Subscribe<ClickSignal>(OnClickSignal);
        }
        
        public void Dispose()
        {
            _inputBus.Unsubscribe<ClickSignal>(OnClickSignal);
        }

        public void SetAction(IClickAction clickAction)
        {
            _clickAction = clickAction;
        }
        
        public void ClearAction(IClickAction clickAction)
        {
            if (_clickAction == clickAction)
                _clickAction = null;
        }
        
        private void OnClickSignal(ClickSignal signal)
        {
            if(_clickAction == null) 
                return;

            if (_screenToGroundService.TryGetGroundPoint(signal.ScreenPosition, out Vector3 groundPoint))
            {
                _clickAction.Execute(groundPoint);
            }
        }
    }
}