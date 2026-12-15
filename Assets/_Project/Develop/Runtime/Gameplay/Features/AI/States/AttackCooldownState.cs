#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;
using Runtime.Utilities.StateMachine;

#endregion

namespace Runtime.Gameplay.Features.AI.States
{
    public class AttackCooldownState : State, IUpdatableState
    {
        private readonly ReactiveVariable<float> _initialTime;
        private readonly ReactiveVariable<float> _currentTime;
        private readonly ReactiveVariable<bool> _inAttackCooldown;

        public AttackCooldownState(Entity entity)
        {
            _initialTime = entity.AttackCooldownInitialTime;
            _currentTime = entity.AttackCooldownCurrentTime;
            _inAttackCooldown = entity.InAttackCooldown;
        }

        public override void Enter()
        {
            base.Enter();

            _currentTime.Value = _initialTime.Value;
            _inAttackCooldown.Value = true;
        }

        public override void Exit()
        {
            base.Exit();

            _inAttackCooldown.Value = false;
        }

        public void Update(float deltaTime)
        {
            if (_currentTime.Value <= 0f)
                return;

            _currentTime.Value -= deltaTime;
        }
    }
}
