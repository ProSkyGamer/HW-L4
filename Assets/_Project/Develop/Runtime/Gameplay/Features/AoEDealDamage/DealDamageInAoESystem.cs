#region

using System;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.RadiusTakeDamage
{
    public class DealDamageInAoESystem : IInitializableSystem, IDisposableSystem
    {
        private Entity _currentEntity;
        private Buffer<Entity> _entitiesBuffer;
        private ReactiveEvent<float> _dealDamageRequest;

        private IDisposable _dealDamageSubscription;

        public void OnInit(Entity entity)
        {
            _currentEntity = entity;
            _entitiesBuffer = entity.RadiusContactEntitiesBuffer;
            _dealDamageRequest = entity.DealAoEDamageRequest;

            _dealDamageSubscription = _dealDamageRequest.Subscribe(OnDealDamageRequest);
        }

        private void OnDealDamageRequest(float damage)
        {
            for (int i = 0; i < _entitiesBuffer.Count; i++)
            {
                Entity damageableEntity = _entitiesBuffer.Items[i];

                EntitiesHelper.DealDamageTo(damageableEntity, _currentEntity, damage);
            }
        }

        public void OnDispose()
        {
            _dealDamageSubscription?.Dispose();
        }
    }
}