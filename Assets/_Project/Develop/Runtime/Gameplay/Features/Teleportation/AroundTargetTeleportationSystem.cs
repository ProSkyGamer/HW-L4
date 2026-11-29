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
    public class AroundTargetTeleportationSystem : IInitializableSystem, IDisposableSystem
    {
        private ICompositeCondition _canTeleportNow;
        private ICompositeCondition _isTeleportAvailable;
        private ReactiveEvent<Vector3> _teleportInitiatedEvent;
        private ReactiveVariable<Entity> _target;
        private ReactiveVariable<float> _aroundTargetMaxDistance;
        private ReactiveVariable<float> _minDistanceToTarget;
        private Transform _transform;
        private ReactiveEvent _aroundTargetTeleportRequest;

        private IDisposable _teleportRequestSubscription;

        private bool CanProcessTeleport => _isTeleportAvailable.Evaluate() && _canTeleportNow.Evaluate();

        public void OnInit(Entity entity)
        {
            _canTeleportNow = entity.CanTeleportNow;
            _isTeleportAvailable = entity.IsTeleportAvailable;
            _transform = entity.Transform;
            _target = entity.CurrentTarget;
            _minDistanceToTarget = entity.TeleportMinDistanceToTarget;
            _aroundTargetMaxDistance = entity.TeleportAroundTargetMaxDistance;
            _teleportInitiatedEvent = entity.TeleportInitiatedEvent;
            _aroundTargetTeleportRequest = entity.AroundTargetTeleportRequest;

            _teleportRequestSubscription = _aroundTargetTeleportRequest.Subscribe(OnTeleportationRequest);
        }

        private void OnTeleportationRequest()
        {
            if (CanProcessTeleport == false)
                return;

            Vector3 teleportationPosition =
                GetRandomPositionAroundTarget(_target.Value.Transform.position, _minDistanceToTarget.Value, _aroundTargetMaxDistance.Value);

            _transform.position = teleportationPosition;
            _teleportInitiatedEvent?.Invoke(teleportationPosition);
        }

        private Vector3 GetRandomPositionAroundTarget(Vector3 target, float minRadius, float maxRadius)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);

            float radius = Mathf.Sqrt(Random.Range(minRadius * minRadius, maxRadius * maxRadius));

            Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;

            return target + offset;
        }

        public void OnDispose()
        {
            _teleportRequestSubscription?.Dispose();
        }
    }
}