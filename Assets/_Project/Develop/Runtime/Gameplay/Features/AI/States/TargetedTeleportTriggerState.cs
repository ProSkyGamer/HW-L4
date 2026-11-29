#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Conditions;
using Runtime.Utilities.Reactive;
using Runtime.Utilities.StateMachine;

#endregion

namespace Runtime.Gameplay.Features.AI.States
{
    public class TargetedTeleportTriggerState : State, IUpdatableState
    {
        private readonly ReactiveEvent _teleportRequest;

        private readonly ICompositeCondition _canTeleportNow;
        private readonly ICompositeCondition _isTeleportAvailable;

        private bool CanProcessTeleport => _isTeleportAvailable.Evaluate() && _canTeleportNow.Evaluate();

        public TargetedTeleportTriggerState(Entity entity)
        {
            _teleportRequest = entity.TargetedTeleportRequest;
            _canTeleportNow = entity.CanTeleportNow;
            _isTeleportAvailable = entity.IsTeleportAvailable;
        }

        public void Update(float deltaTime)
        {
            if (CanProcessTeleport == false)
                return;

            _teleportRequest?.Invoke();
        }
    }
}