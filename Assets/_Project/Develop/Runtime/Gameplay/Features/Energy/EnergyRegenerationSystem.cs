#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Conditions;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.ApplyDamage
{
    public class EnergyRegenerationSystem : IInitializableSystem,
        IUpdatableSystem
    {
        private ReactiveVariable<int> _flatEnergyRegenerationAmount;
        private ReactiveVariable<float> _percentageEnergyRegenerationAmount;
        private ICompositeCondition _canRegenerateEnergyNow;
        private ICompositeCondition _isEnergyRegenerationAvailable;
        private ReactiveEvent<int> _energyRegeneratedEvent;
        private ReactiveVariable<int> _currentEnergy;
        private ReactiveVariable<int> _maxEnergy;

        private bool CanProcessEnergyRegeneration => _isEnergyRegenerationAvailable.Evaluate() && _canRegenerateEnergyNow.Evaluate();

        public void OnInit(Entity entity)
        {
            entity.TryGetFlatRegenerationEnergyAmount(out _flatEnergyRegenerationAmount);
            entity.TryGetPercentageRegenerationEnergyAmount(out _percentageEnergyRegenerationAmount);

            _canRegenerateEnergyNow = entity.CanRegenerateEnergyNow;
            _isEnergyRegenerationAvailable = entity.IsEnergyRegenerationAvailable;
            _energyRegeneratedEvent = entity.EnergyRegeneratedEvent;
            _currentEnergy = entity.CurrentEnergy;
            _maxEnergy = entity.MaxEnergy;
        }

        public void OnUpdate(float deltaTime)
        {
            if (CanProcessEnergyRegeneration == false)
                return;

            int regeneratingEnergy = GetEnergyRegenerationAmount();
            _currentEnergy.Value = Mathf.Clamp(_currentEnergy.Value + regeneratingEnergy, 0, _maxEnergy.Value);
            _energyRegeneratedEvent?.Invoke(regeneratingEnergy);

            Debug.Log($"Regenerated {regeneratingEnergy}, new energy: {_currentEnergy.Value}");
        }

        private int GetEnergyRegenerationAmount()
        {
            int energyRegenerationAmount = 0;

            if (_flatEnergyRegenerationAmount != null)
                energyRegenerationAmount += _flatEnergyRegenerationAmount.Value;

            if (_percentageEnergyRegenerationAmount != null)
                energyRegenerationAmount += (int)(_percentageEnergyRegenerationAmount.Value * _maxEnergy.Value);

            return energyRegenerationAmount;
        }
    }
}