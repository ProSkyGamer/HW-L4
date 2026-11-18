#region

using System;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.HealthFeature
{
    public class SelfReleaseCountdownSystem : IInitializableSystem, IUpdatableSystem, IDisposable
    {
        private ReactiveVariable<bool> _isDead;
        private ReactiveVariable<float> _initialTime;
        private ReactiveVariable<float> _currentTime;
        private ReactiveVariable<bool> _inSelfReleaseProcess;

        private IDisposable _isDeadSubscription;

        public void OnInit(Entity entity)
        {
            _isDead = entity.IsDead;
            _initialTime = entity.SelfReleaseInitialTime;
            _currentTime = entity.SelfReleaseCurrentTime;
            _inSelfReleaseProcess = entity.IsInSelfReleaseProcess;

            _isDead.Subscribe(OnDead);
        }

        private void OnDead(bool arg1, bool isDead)
        {
            if (isDead == false)
                return;

            Debug.Log("dead, countdown started");

            _currentTime.Value = _initialTime.Value;
            _inSelfReleaseProcess.Value = true;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_inSelfReleaseProcess.Value == false)
                return;

            _currentTime.Value -= deltaTime;
        }

        public void Dispose()
        {
            _isDeadSubscription?.Dispose();
        }
    }
}