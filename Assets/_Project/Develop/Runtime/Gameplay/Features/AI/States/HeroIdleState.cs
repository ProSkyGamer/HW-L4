#region

using System;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Conditions;
using Runtime.Utilities.Reactive;
using Runtime.Utilities.StateMachine;

#endregion

namespace Runtime.Gameplay.Features.AI.States
{
    public class HeroIdleState : State, IUpdatableState
    {
        private readonly ReactiveEvent _startAttackRequest;
        private readonly ICompositeCondition _canStartAttack;

        private IDisposable _startAttackRequestSubscription;

        public bool IsAttackRequested { get; private set; }

        public HeroIdleState(Entity entity)
        {
            _startAttackRequest = entity.StartAttackRequest;
            _canStartAttack = entity.CanStartAttack;
        }

        public override void Enter()
        {
            base.Enter();

            IsAttackRequested = false;
            _startAttackRequestSubscription = _startAttackRequest.Subscribe(OnStartAttackRequest);
        }

        public override void Exit()
        {
            base.Exit();

            _startAttackRequestSubscription?.Dispose();
            _startAttackRequestSubscription = null;

            IsAttackRequested = false;
        }

        public void Update(float deltaTime)
        {
            IsAttackRequested = false;
        }

        private void OnStartAttackRequest()
        {
            if (_canStartAttack.Evaluate())
                IsAttackRequested = true;
        }
    }
}
