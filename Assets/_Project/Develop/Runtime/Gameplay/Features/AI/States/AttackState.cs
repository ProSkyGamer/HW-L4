#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;
using Runtime.Utilities.StateMachine;

#endregion

namespace Runtime.Gameplay.Features.AI.States
{
    public class AttackState : State, IUpdatableState
    {
        private readonly ReactiveVariable<bool> _inAttackProcess;
        private readonly ReactiveVariable<float> _processInitialTime;
        private readonly ReactiveVariable<float> _processCurrentTime;
        private readonly ReactiveVariable<float> _delayTime;

        private readonly ReactiveEvent _startAttackEvent;
        private readonly ReactiveEvent _attackDelayEndEvent;
        private readonly ReactiveEvent _endAttackEvent;
        private readonly ReactiveEvent _attackCancelledEvent;

        private bool _isDelayEndTriggered;

        public AttackState(Entity entity)
        {
            _inAttackProcess = entity.InAttackProcess;
            _processInitialTime = entity.AttackProcessInitialTime;
            _processCurrentTime = entity.AttackProcessCurrentTime;
            _delayTime = entity.AttackDelayTime;

            _startAttackEvent = entity.StartAttackEvent;
            _attackDelayEndEvent = entity.AttackDelayEndEvent;
            _endAttackEvent = entity.EndAttackEvent;
            _attackCancelledEvent = entity.AttackCancelledEvent;
        }

        public override void Enter()
        {
            base.Enter();

            _isDelayEndTriggered = false;
            _processCurrentTime.Value = 0f;
            _inAttackProcess.Value = true;

            _startAttackEvent?.Invoke();
        }

        public override void Exit()
        {
            base.Exit();

            bool isCompleted = _processCurrentTime.Value >= _processInitialTime.Value;

            _inAttackProcess.Value = false;

            if (isCompleted)
                _endAttackEvent?.Invoke();
            else
                _attackCancelledEvent?.Invoke();
        }

        public void Update(float deltaTime)
        {
            if (_processCurrentTime.Value >= _processInitialTime.Value)
                return;

            _processCurrentTime.Value += deltaTime;

            if (_isDelayEndTriggered || _processCurrentTime.Value < _delayTime.Value)
                return;

            _isDelayEndTriggered = true;
            _attackDelayEndEvent?.Invoke();
        }
    }
}
