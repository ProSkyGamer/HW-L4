#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Contacts
{
    public class BodyContactEntitiesConversionSystem : IInitializableSystem, IUpdatableSystem
    {
        private Buffer<Collider> _bodyCollidersContactsBuffer;
        private Buffer<Entity> _bodyEntitiesContactsBuffer;
        private readonly ColliderRegistryService _colliderRegistryService;

        public BodyContactEntitiesConversionSystem(ColliderRegistryService colliderRegistryService)
        {
            _colliderRegistryService = colliderRegistryService;
        }

        public void OnInit(Entity entity)
        {
            _bodyCollidersContactsBuffer = entity.BodyContactCollidersBuffer;
            _bodyEntitiesContactsBuffer = entity.BodyContactEntitiesBuffer;
        }

        public void OnUpdate(float deltaTime)
        {
            EntitiesHelper.ConvertCollidersToEntities(_colliderRegistryService, _bodyCollidersContactsBuffer, _bodyEntitiesContactsBuffer);
        }
    }
}