#region

using System;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.ApplyDamage
{
    public class ApplyDamageSystem : IInitializableSystem,
        IDisposableSystem
    {
        private ReactiveEvent<float> _applyDamageRequest;
        private ReactiveVariable<float> _currentHealth;
        private ReactiveVariable<float> _maxHealth;
        private ReactiveVariable<bool> _isDead;

        private IDisposable _dealDamageRequestSubscription;

        public void OnInit(Entity entity)
        {
            _applyDamageRequest = entity.ApplyDamageRequest;
            _currentHealth = entity.CurrentHealth;
            _isDead = entity.IsDead;
            _maxHealth = entity.MaxHealth;

            _dealDamageRequestSubscription = _applyDamageRequest.Subscribe(OnApplyDamageRequest);
        }

        private void OnApplyDamageRequest(float damage)
        {
            if (_isDead.Value)
                return;

            if (damage <= 0)
                throw new ArgumentOutOfRangeException(nameof(damage), "Damage cannot be less or equal to 0");

            _currentHealth.Value = Mathf.Clamp(_currentHealth.Value - damage, 0, _maxHealth.Value);
            Debug.Log($"Dealing damage {damage}, new health {_currentHealth.Value}");
        }

        public void OnDispose()
        {
            _dealDamageRequestSubscription?.Dispose();
        }
    }
}