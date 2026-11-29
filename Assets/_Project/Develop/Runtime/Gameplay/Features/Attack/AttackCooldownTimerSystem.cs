#region

using System;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Attack
{
    public class AttackCooldownTimerSystem : IInitializableSystem,
        IUpdatableSystem,
        IDisposableSystem
    {
        private ReactiveVariable<float> _currentTime;
        private ReactiveVariable<float> _initialTime;
        private ReactiveVariable<bool> _inAttackCooldown;

        private ReactiveEvent _endAttackEvent;

        private IDisposable _endAttackEventSubscription;

        public void OnInit(Entity entity)
        {
            _currentTime = entity.AttackCooldownCurrentTime;
            _initialTime = entity.AttackCooldownInitialTime;
            _inAttackCooldown = entity.InAttackCooldown;

            _endAttackEvent = entity.EndAttackEvent;

            _endAttackEventSubscription = _endAttackEvent.Subscribe(OnEndAttack);
        }

        private void OnEndAttack()
        {
            Debug.Log("start attack cd");
            _currentTime.Value = _initialTime.Value;
            _inAttackCooldown.Value = true;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_inAttackCooldown.Value == false)
                return;

            _currentTime.Value -= deltaTime;

            if (IsCooldownOver())
            {
                _inAttackCooldown.Value = false;
                Debug.Log("CD finish");
            }
        }

        private bool IsCooldownOver()
        {
            return _currentTime.Value <= 0;
        }

        public void OnDispose()
        {
            _endAttackEventSubscription?.Dispose();
        }
    }
}