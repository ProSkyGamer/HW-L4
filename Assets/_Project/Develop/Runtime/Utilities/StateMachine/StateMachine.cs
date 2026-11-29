#region

using System;
using System.Collections.Generic;
using System.Linq;
using Runtime.Utilities.Conditions;

#endregion

namespace Runtime.Utilities.StateMachine
{
    public class StateMachine<TState> : State, IUpdatableState, IDisposable where TState : class, IState
    {
        private readonly List<StateNode<TState>> _states = new();

        protected StateNode<TState> CurrentState { get; private set; }

        private bool _isRunning;

        private readonly List<IDisposable> _disposables;

        public StateMachine(List<IDisposable> disposables)
        {
            _disposables = disposables;
        }

        public void AddState(TState state)
        {
            StateNode<TState> stateNode = new(state);
            _states.Add(stateNode);
        }

        public void AddTransition(TState fromState, TState toState, ICondition condition)
        {
            StateNode<TState> from = _states.First(node => node.State == fromState);
            StateNode<TState> to = _states.First(node => node.State == toState);

            from.AddTransition(new StateTransition<TState>(to, condition));
        }

        public override void Enter()
        {
            base.Enter();

            if (CurrentState != null)
                CurrentState.State.Enter();
            else
                SwitchState(_states[0]);

            _isRunning = true;
        }

        private void SwitchState(StateNode<TState> stateNode)
        {
            CurrentState?.State.Exit();

            CurrentState = stateNode;
            CurrentState.State.Enter();
        }

        public override void Exit()
        {
            base.Exit();

            _isRunning = false;

            CurrentState?.State.Exit();
        }

        public void Update(float deltaTime)
        {
            if (_isRunning == false)
                return;

            foreach (StateTransition<TState> stateTransition in CurrentState.Transitions)
            {
                if (stateTransition.Condition.Evaluate())
                {
                    SwitchState(stateTransition.ToState);

                    break;
                }
            }

            UpdateInternal(deltaTime);
        }

        protected virtual void UpdateInternal(float deltaTime) { }

        public void Dispose()
        {
            _isRunning = false;

            foreach (StateNode<TState> stateNode in _states)
            {
                if (stateNode.State is IDisposable disposable)
                    disposable.Dispose();
            }

            foreach (IDisposable disposable in _disposables)
            {
                disposable.Dispose();
            }

            _disposables.Clear();
        }
    }
}