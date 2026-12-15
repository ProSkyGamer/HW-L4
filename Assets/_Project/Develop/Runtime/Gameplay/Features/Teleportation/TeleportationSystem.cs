#region

using System;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Conditions;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Teleportation
{
    public class TeleportationSystem : IInitializableSystem, IDisposableSystem
    {
        private ICompositeCondition _canTeleportNow;
        private ICompositeCondition _isTeleportAvailable;
        private ReactiveEvent<Vector3> _teleportRequest;
        private ReactiveEvent<Vector3> _teleportInitiatedEvent;
        private Transform _transform;

        private IDisposable _teleportRequestSubscription;

        private bool CanProcessTeleport => _isTeleportAvailable.Evaluate() && _canTeleportNow.Evaluate();

        public void OnInit(Entity entity)
        {
            _canTeleportNow = entity.CanTeleportNow;
            _isTeleportAvailable = entity.IsTeleportAvailable;
            _teleportRequest = entity.TeleportRequest;
            _teleportInitiatedEvent = entity.TeleportInitiatedEvent;
            _transform = entity.Transform;

            _teleportRequestSubscription = _teleportRequest.Subscribe(OnTeleportRequest);
        }

        private void OnTeleportRequest(Vector3 position)
        {
            if (CanProcessTeleport == false)
                return;

            _transform.position = position;
            _teleportInitiatedEvent?.Invoke(position);
        }

        public void OnDispose()
        {
            _teleportRequestSubscription?.Dispose();
        }
    }
}
