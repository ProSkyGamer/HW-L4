#region

using Runtime.Utilities.Conditions;

#endregion

namespace Runtime.Utilities.StateMachine
{
    public class StateTransition<TState> where TState : class, IState
    {
        public StateNode<TState> ToState { get; }
        public ICondition Condition { get; }

        public StateTransition(StateNode<TState> toState, ICondition condition)
        {
            ToState = toState;
            Condition = condition;
        }
    }
}