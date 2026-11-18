#region

using System;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Conditions;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.Energy
{
    public class EnergyRegenerationProcessTimerSystem : IInitializableSystem,
        IUpdatableSystem, IDisposable
    {
        private ReactiveVariable<float> _initialCooldown;
        private ReactiveVariable<float> _currentCooldown;
        private ReactiveEvent<int> _energyRegeneratedEvent;
        private ICompositeCondition _canRegenerateEnergyNow;
        private ICompositeCondition _isEnergyRegenerationAvailable;

        private IDisposable _energyRegeneratedSubscription;

        private bool CanProcessEnergyRegenerationTimer => _isEnergyRegenerationAvailable.Evaluate() && _canRegenerateEnergyNow.Evaluate() == false;

        public void OnInit(Entity entity)
        {
            _initialCooldown = entity.EnergyRegenerationInitialCooldown;
            _currentCooldown = entity.EnergyRegenerationCurrentCooldown;
            _canRegenerateEnergyNow = entity.CanRegenerateEnergyNow;
            _energyRegeneratedEvent = entity.EnergyRegeneratedEvent;
            _isEnergyRegenerationAvailable = entity.IsEnergyRegenerationAvailable;

            _energyRegeneratedSubscription = _energyRegeneratedEvent.Subscribe(OnEnergyRegenerated);
        }

        private void OnEnergyRegenerated(int obj)
        {
            _currentCooldown.Value = _initialCooldown.Value;
        }

        public void OnUpdate(float deltaTime)
        {
            if (CanProcessEnergyRegenerationTimer == false)
                return;

            _currentCooldown.Value -= deltaTime;
        }

        public void Dispose()
        {
            _energyRegeneratedSubscription?.Dispose();
        }
    }
}