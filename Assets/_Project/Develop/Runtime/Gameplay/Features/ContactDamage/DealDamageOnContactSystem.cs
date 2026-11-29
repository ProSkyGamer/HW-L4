#region

using System.Collections.Generic;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.ContactDamage
{
    public class DealDamageOnContactSystem : IInitializableSystem, IUpdatableSystem
    {
        private Entity _currentEntity;
        private readonly List<Entity> _processedEntities = new();
        private readonly List<Entity> _removingProcessed = new();
        private Buffer<Entity> _bodyContactEntitiesBuffer;
        private ReactiveVariable<float> _contactDamage;

        public void OnInit(Entity entity)
        {
            _currentEntity = entity;
            _bodyContactEntitiesBuffer = entity.BodyContactEntitiesBuffer;
            _contactDamage = _currentEntity.BodyContactDamage;
        }

        public void OnUpdate(float deltaTime)
        {
            List<Entity> contacts = new();

            for (int i = 0; i < _bodyContactEntitiesBuffer.Count; i++)
            {
                Entity processingEntity = _bodyContactEntitiesBuffer.Items[i];
                contacts.Add(processingEntity);

                if (_processedEntities.Contains(processingEntity))
                    continue;

                EntitiesHelper.DealDamageTo(processingEntity, _currentEntity, _contactDamage.Value);
                _processedEntities.Add(processingEntity);
            }

            foreach (Entity entity in _processedEntities)
            {
                if (contacts.Contains(entity))
                    continue;

                _removingProcessed.Add(entity);
            }

            foreach (Entity removingEntity in _removingProcessed)
            {
                _processedEntities.Remove(removingEntity);
            }

            _removingProcessed.Clear();
        }
    }
}