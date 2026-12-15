#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;
using Runtime.Utilities.StateMachine;
using UnityEngine;
using Random = UnityEngine.Random;

#endregion

namespace Runtime.Gameplay.Features.AI.States
{
    public class TargetedTeleportState : State, IUpdatableState
    {
        private readonly ReactiveEvent<Vector3> _teleportRequest;
        private readonly ReactiveVariable<Entity> _target;
        private readonly ReactiveVariable<float> _teleportRadius;
        private readonly ReactiveVariable<float> _spreadAngle;
        private readonly ReactiveVariable<float> _minDistanceToTarget;
        private readonly Transform _transform;

        public TargetedTeleportState(Entity entity)
        {
            _teleportRequest = entity.TeleportRequest;
            _target = entity.CurrentTarget;
            _teleportRadius = entity.TeleportRadius;
            _spreadAngle = entity.TargetedTeleportSpreadAngle;
            _minDistanceToTarget = entity.TeleportMinDistanceToTarget;
            _transform = entity.Transform;
        }

        public override void Enter()
        {
            base.Enter();

            if (_target.Value == null)
                return;

            Vector3 position = GetTargetedTeleportPosition(_transform.position, _target.Value.Transform.position, _teleportRadius.Value,
                _minDistanceToTarget.Value, _spreadAngle.Value);

            _teleportRequest?.Invoke(position);
        }

        public void Update(float deltaTime)
        {
        }

        private Vector3 GetTargetedTeleportPosition(Vector3 origin, Vector3 target, float maxDistance, float minDistanceToTarget, float spreadAngle)
        {
            Vector3 toTarget = target - origin;
            toTarget.y = 0f;

            float distanceToTarget = toTarget.magnitude;

            if (distanceToTarget <= minDistanceToTarget)
                return origin;

            float distance = Mathf.Min(distanceToTarget - minDistanceToTarget, maxDistance);

            float halfAngle = spreadAngle * .5f;
            float randomAngle = Random.Range(-halfAngle, halfAngle);
            Vector3 direction = Quaternion.AngleAxis(randomAngle, Vector3.up) * (toTarget / distanceToTarget);

            return origin + direction * distance;
        }
    }
}
