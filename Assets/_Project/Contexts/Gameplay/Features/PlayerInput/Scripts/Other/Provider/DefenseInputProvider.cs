using System;
using Template.Features.NewInputFeature;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Gameplay.Features.PlayerInput
{
    public class DefenseInputProvider : IInputProvider, IDisposable
    {
        private readonly IInputBus _bus;
        private readonly GameInputActions _actions;

        public DefenseInputProvider(IInputBus bus)
        {
            _bus = bus;

            _actions = new GameInputActions();

            _actions.Defence.Click.performed += OnClickPerformed;
        }

        public void Enable()
        {
            _actions.Defence.Enable();
        }

        public void Disable()
        {
            _actions.Defence.Disable();
        }

        public void Dispose()
        {
            _actions.Defence.Click.performed -= OnClickPerformed;

            Disable();

            _actions.Dispose();
        }

        private void OnClickPerformed(InputAction.CallbackContext context)
        {
            Vector2 screenPosition = _actions.Defence.Point.ReadValue<Vector2>();

            _bus.Publish(new ClickSignal(screenPosition));
        }
    }
}