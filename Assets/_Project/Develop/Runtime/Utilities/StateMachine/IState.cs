#region

using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Utilities.StateMachine
{
    public interface IState
    {
        public IReadonlyEvent Entered { get; }
        public IReadonlyEvent Exited { get; }

        public void Enter();
        public void Exit();
    }
}