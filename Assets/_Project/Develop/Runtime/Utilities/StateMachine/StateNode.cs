#region

using System.Collections.Generic;

#endregion

namespace Runtime.Utilities.StateMachine
{
    public class StateNode<TState> where TState : class, IState
    {
        public TState State { get; }

        private readonly List<StateTransition<TState>> _transitions = new();

        public IReadOnlyList<StateTransition<TState>> Transitions => _transitions;

        public StateNode(TState state)
        {
            State = state;
        }

        public void AddTransition(StateTransition<TState> stateTransition)
        {
            _transitions.Add(stateTransition);
        }
    }
}