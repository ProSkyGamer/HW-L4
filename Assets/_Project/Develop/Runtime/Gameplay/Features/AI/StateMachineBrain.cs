namespace Runtime.Gameplay.Features.AI
{
    public class StateMachineBrain : IBrain
    {
        private readonly AIStateMachine _stateMachine;

        public StateMachineBrain(AIStateMachine stateMachine)
        {
            _stateMachine = stateMachine;
        }

        private bool _isEnabled;

        public void Enable()
        {
            _stateMachine.Enter();
            _isEnabled = true;
        }

        public void Update(float deltaTime)
        {
            if (_isEnabled == false)
                return;

            _stateMachine.Update(deltaTime);
        }

        public void Disable()
        {
            _stateMachine.Exit();
            _isEnabled = false;
        }

        public void Dispose()
        {
            _isEnabled = false;
            _stateMachine.Dispose();
        }
    }
}