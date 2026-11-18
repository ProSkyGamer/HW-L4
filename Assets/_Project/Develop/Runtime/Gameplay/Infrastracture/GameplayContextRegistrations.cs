#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Mono;
using Runtime.Infrastructure.DI;
using Runtime.Utilities.AssetsManager;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Infrastracture
{
    public class GameplayContextRegistrations
    {
        public static void ProcessRegistrations(DIContainer container)
        {
            Debug.Log("Registering really hard");

            container.RegisterAsSingle(CreateEntitiesFactory);
            container.RegisterAsSingle(CreateEntitiesLiveContext);
            container.RegisterAsSingle(CreateColliderRegistryService);
            container.RegisterAsSingle(CreateMonoEntitiesFactory).NonLazy();
        }

        private static EntitiesFactory CreateEntitiesFactory(DIContainer c)
        {
            return new EntitiesFactory(c);
        }

        private static EntitiesLiveContext CreateEntitiesLiveContext(DIContainer c)
        {
            return new EntitiesLiveContext();
        }

        private static ColliderRegistryService CreateColliderRegistryService(DIContainer c)
        {
            return new ColliderRegistryService();
        }

        private static MonoEntitiesFactory CreateMonoEntitiesFactory(DIContainer c)
        {
            return new MonoEntitiesFactory(c.Resolve<ResourcesAssetsLoader>(),
                c.Resolve<EntitiesLiveContext>(),
                c.Resolve<ColliderRegistryService>());
        }
    }
}