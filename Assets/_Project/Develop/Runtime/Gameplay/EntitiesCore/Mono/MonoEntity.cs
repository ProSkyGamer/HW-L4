#region

using UnityEngine;

#endregion

namespace Runtime.Gameplay.EntitiesCore.Mono
{
    public class MonoEntity : MonoBehaviour
    {
        private ColliderRegistryService _colliderRegistryService;

        public void Initialize(ColliderRegistryService colliderRegistryService)
        {
            _colliderRegistryService = colliderRegistryService;
        }

        public void Link(Entity entity)
        {
            MonoEntityRegistrator[] registrators = GetComponentsInChildren<MonoEntityRegistrator>();

            if (registrators != null)
                foreach (MonoEntityRegistrator registrator in registrators)
                {
                    registrator.Register(entity);
                }

            foreach (Collider collider in GetComponentsInChildren<Collider>())
            {
                _colliderRegistryService.Register(collider, entity);
            }
        }

        public void Cleanup(Entity entity)
        {
            foreach (Collider collider in GetComponentsInChildren<Collider>())
            {
                _colliderRegistryService.Unregister(collider);
            }
        }
    }
}