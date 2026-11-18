#region

using System;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Energy
{
    public class EnergyConsumptionOnTeleportSystem : IInitializableSystem, IDisposable
    {
        private ReactiveEvent<Vector3> _teleportInitiatedEvent;
        private ReactiveVariable<int> _currentEnergy;
        private ReactiveVariable<int> _energyCostPerTeleport;

        private IDisposable _teleportInitiatedSubscription;

        public void OnInit(Entity entity)
        {
            _teleportInitiatedEvent = entity.TeleportInitiatedEvent;
            _currentEnergy = entity.CurrentEnergy;
            _energyCostPerTeleport = entity.EnergyCostPerTeleport;

            _teleportInitiatedSubscription = _teleportInitiatedEvent.Subscribe(OnTeleportInitiated);
        }

        private void OnTeleportInitiated(Vector3 obj)
        {
            _currentEnergy.Value = Mathf.Max(0, _currentEnergy.Value - _energyCostPerTeleport.Value);

            Debug.Log($"consumed {_energyCostPerTeleport.Value} left {_currentEnergy.Value}");
        }

        public void Dispose()
        {
            _teleportInitiatedSubscription?.Dispose();
        }
    }
}