using System;
using Gameplay.Features.StateMachine;
using Template.Features.Presenters;
using Template.Features.UIExtensions;
using UnityEngine;

namespace Gameplay.Features.GameplayStates
{
    public class GameplayStatePresenter : IDefaultClassPresenter
    {
        private readonly IGameplayStatesContext _context;
        private TextView _view;
        
        private IDisposable _stateDisposable;
        private IDisposable _timerDisposable;

        private string _name;

        public GameplayStatePresenter(IGameplayStatesContext context, TextView view)
        {
            _context = context;
            _view = view;
        }

        public void Init()
        {
            _stateDisposable = _context.ActiveLeaf.Subscribe(OnStateChanged);
            OnStateChanged(null, _context.ActiveLeaf.Value);
        }

        public void Dispose()
        {
            _stateDisposable?.Dispose();
            _timerDisposable?.Dispose();
        }

        private void OnStateChanged(IState oldState, IState newState)
        {
            _timerDisposable?.Dispose();
            _timerDisposable = null;

            if (newState is not IDisplayableState displayable)
            {
                _view.SetText(string.Empty);
                return;
            }

            _name = displayable.DisplayName;

            if (newState is ITimedState timed)
            {
                _timerDisposable = timed.TimeLeft.Subscribe((_, left) => RenderTimed(left));
                RenderTimed(timed.TimeLeft.Value);
            }
            else
            {
                _view.SetText(_name);
            }
        }

        private void RenderTimed(float left)
        {
            _view.SetText($"{_name}: {Mathf.CeilToInt(left)}");
        }
    }
}