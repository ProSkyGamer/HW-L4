namespace Runtime.Utilities.StateMachine
{
    public interface IUpdatableState : IState
    {
        public void Update(float deltaTime);
    }
}