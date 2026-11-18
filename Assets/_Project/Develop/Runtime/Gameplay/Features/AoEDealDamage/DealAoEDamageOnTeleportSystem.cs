#region

using System;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.RadiusTakeDamage
{
    public class DealAoEDamageOnTeleportSystem : IInitializableSystem, IDisposableSystem
    {
        private ReactiveEvent<Vector3> _teleportInitiatedEvent;
        private ReactiveEvent<float> _dealAoEDamageRequest;
        private ReactiveVariable<float> _aoeDamageMultiplier;

        private IDisposable _teleportationInitiatedSubscription;

        public void OnInit(Entity entity)
        {
            _teleportInitiatedEvent = entity.TeleportInitiatedEvent;
            _dealAoEDamageRequest = entity.DealAoEDamageRequest;
            _aoeDamageMultiplier = entity.AoEDamageMultiplier;

            _teleportationInitiatedSubscription = _teleportInitiatedEvent.Subscribe(OnTeleportInitiated);
        }

        private void OnTeleportInitiated(Vector3 obj)
        {
            _dealAoEDamageRequest?.Invoke(_aoeDamageMultiplier.Value);
        }

        public void OnDispose()
        {
            _teleportationInitiatedSubscription?.Dispose();
        }
    }
}