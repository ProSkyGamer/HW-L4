#region

using System;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Conditions;
using Runtime.Utilities.Reactive;
using UnityEngine;
using Random = UnityEngine.Random;

#endregion

namespace Runtime.Gameplay.Features.Teleportation
{
    public class TargetedTeleportationSystem : IInitializableSystem, IDisposableSystem
    {
        private ICompositeCondition _canTeleportNow;
        private ICompositeCondition _isTeleportAvailable;
        private ReactiveVariable<float> _teleportRange;
        private ReactiveEvent<Vector3> _teleportInitiatedEvent;
        private Transform _transform;
        private ReactiveEvent _targetedTeleportRequest;
        private ReactiveVariable<Entity> _targetedTeleportationTarget;
        private ReactiveVariable<float> _targetedTeleportationSpreadAngle;
        private ReactiveVariable<float> _targetedTeleportationMinDistanceToTarget;

        private IDisposable _randomTeleportRequestSubscription;

        private bool CanProcessTeleport => _isTeleportAvailable.Evaluate() && _canTeleportNow.Evaluate();

        public void OnInit(Entity entity)
        {
            _canTeleportNow = entity.CanTeleportNow;
            _isTeleportAvailable = entity.IsTeleportAvailable;
            _teleportRange = entity.TeleportRadius;
            _transform = entity.Transform;
            _teleportInitiatedEvent = entity.TeleportInitiatedEvent;
            _targetedTeleportRequest = entity.TargetedTeleportRequest;
            _targetedTeleportationTarget = entity.CurrentTarget;
            _targetedTeleportationSpreadAngle = entity.TargetedTeleportSpreadAngle;
            _targetedTeleportationMinDistanceToTarget = entity.TeleportMinDistanceToTarget;

            _randomTeleportRequestSubscription = _targetedTeleportRequest.Subscribe(OnTeleportationRequest);
        }

        private void OnTeleportationRequest()
        {
            if (CanProcessTeleport == false)
                return;

            Vector3 teleportationPosition = GetTargetedTeleportPosition(_transform.position, _targetedTeleportationTarget.Value.Transform.position,
                _teleportRange.Value, _targetedTeleportationMinDistanceToTarget.Value, _targetedTeleportationSpreadAngle.Value);

            _transform.position = teleportationPosition;
            _teleportInitiatedEvent?.Invoke(teleportationPosition);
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

        public void OnDispose()
        {
            _randomTeleportRequestSubscription?.Dispose();
        }
    }
}