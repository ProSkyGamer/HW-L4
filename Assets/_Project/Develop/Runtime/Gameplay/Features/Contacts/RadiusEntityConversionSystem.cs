#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Contacts
{
    public class RadiusEntityConversionSystem : IInitializableSystem, IUpdatableSystem
    {
        private Buffer<Collider> _radiusContactCollidersBuffer;
        private Buffer<Entity> _radiusContactEntitiesBuffer;
        private readonly ColliderRegistryService _colliderRegistryService;

        public RadiusEntityConversionSystem(ColliderRegistryService colliderRegistryService)
        {
            _colliderRegistryService = colliderRegistryService;
        }

        public void OnInit(Entity entity)
        {
            _radiusContactCollidersBuffer = entity.RadiusContactCollidersBuffer;
            _radiusContactEntitiesBuffer = entity.RadiusContactEntitiesBuffer;
        }

        public void OnUpdate(float deltaTime)
        {
            EntitiesHelper.ConvertCollidersToEntities(_colliderRegistryService, _radiusContactCollidersBuffer, _radiusContactEntitiesBuffer);
        }
    }
}