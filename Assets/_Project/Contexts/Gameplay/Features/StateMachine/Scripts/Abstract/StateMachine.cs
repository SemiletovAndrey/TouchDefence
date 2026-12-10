using System;
using System.Collections.Generic;
using System.Linq;
using Contexts.Scripts.Utilities.Reactive;
using Template.Scripts.Utils;

namespace Gameplay.Features.StateMachine
{
    public abstract class StateMachine<TState> : State, IUpdatableState, IActiveLeafProvider, IDisposable where TState : class, IState
    {
        private List<StateNode<TState>> _states = new();

        private StateNode<TState> _currentState;
        private readonly ReactiveVariable<IState> _activeLeaf = new ReactiveVariable<IState>();

        private bool _isRunning;
        
        private List<IDisposable> _disposables;
        private IDisposable _childLeafDisposable;

        protected StateMachine(List<IDisposable> disposables)
        {
            _disposables = new List<IDisposable>(disposables);
        }

        public IReadOnlyVariable<IState> ActiveLeaf => _activeLeaf;
        protected TState CurrentState => _currentState.State;
        
        public void Dispose()
        {
            _isRunning = false;
            foreach (var stateNode in _states)
            {
                if(stateNode.State is IDisposable disposableState)
                    disposableState.Dispose();
            }
            
            _states.Clear();
            
            foreach (var disposable in _disposables)
                disposable.Dispose();
            
            _disposables.Clear();
        }

        public void AddState(TState state)
        {
            _states.Add(new StateNode<TState>(state));
        }

        public void AddTransition(TState fromState, TState toState, ICondition condition)
        {
            StateNode<TState> from = _states.First(stateNode => stateNode.State == fromState);
            StateNode<TState> to = _states.First(stateNode => stateNode.State == toState);

            from.AddTransition(new StateTransition<TState>(to, condition));
        }

        public void Update(float deltaTime)
        {
            if(!_isRunning)
                return;

            foreach (StateTransition<TState> transition in _currentState.Transitions)
            {
                if (transition.Condition.Evaluate())
                {
                    SwitchState(transition.ToState);
                    break;
                }
            }

            UpdateLogic(deltaTime);
        }

        protected virtual void UpdateLogic(float deltaTime) { }

        public override void Enter()
        {
            base.Enter();
            
            if(_currentState == null)
                SwitchState(_states[0]);
            
            _isRunning = true;
        }

        public override void Exit()
        {
            base.Exit();
            
            _currentState?.State?.Exit();
            
            _isRunning = false;
        }

        private void SwitchState(StateNode<TState> nextState)
        {
            _childLeafDisposable?.Dispose();
            _childLeafDisposable = null;
            
            _currentState?.State.Exit();
            _currentState = nextState;

            TState state = _currentState.State;

            if (state is IActiveLeafProvider nested)
            {
                _childLeafDisposable = nested.ActiveLeaf.Subscribe((_, leaf) => _activeLeaf.Value = leaf);
                state.Enter();
                _activeLeaf.Value = nested.ActiveLeaf.Value;
            }
            else
            {
                state.Enter();
                _activeLeaf.Value = state;
            }
        }

    }
}