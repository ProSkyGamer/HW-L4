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
    public class TeleportationCooldownProcessSystem : IInitializableSystem, IUpdatableSystem, IDisposableSystem
    {
        private ReactiveVariable<float> _teleportInitialCooldown;
        private ReactiveVariable<float> _teleportCurrentCooldown;
        private ICompositeCondition _canTeleportNow;
        private ICompositeCondition _isTeleportAvailable;
        private ReactiveEvent<Vector3> _teleportInitiatedEvent;

        private IDisposable _teleportInitiatedSubscription;

        private bool CanProcessTeleportCooldown => _isTeleportAvailable.Evaluate() && _canTeleportNow.Evaluate() == false;

        public void OnInit(Entity entity)
        {
            _teleportInitialCooldown = entity.TeleportInitialCooldown;
            _teleportCurrentCooldown = entity.TeleportationCurrentCooldown;
            _canTeleportNow = entity.CanTeleportNow;
            _isTeleportAvailable = entity.IsTeleportAvailable;
            _teleportInitiatedEvent = entity.TeleportInitiatedEvent;

            _teleportInitiatedSubscription = _teleportInitiatedEvent.Subscribe(OnTeleportationInitiated);
        }

        private void OnTeleportationInitiated(Vector3 obj)
        {
            _teleportCurrentCooldown.Value = _teleportInitialCooldown.Value;
        }

        public void OnUpdate(float deltaTime)
        {
            if (CanProcessTeleportCooldown == false)
                return;

            _teleportCurrentCooldown.Value -= deltaTime;
        }

        public void OnDispose()
        {
            _teleportInitiatedSubscription?.Dispose();
        }
    }
}