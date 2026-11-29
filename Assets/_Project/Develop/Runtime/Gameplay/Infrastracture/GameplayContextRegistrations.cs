#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Mono;
using Runtime.Gameplay.Features.AI;
using Runtime.Gameplay.Features.AI.States;
using Runtime.Gameplay.Infrastracture.GameInput;
using Runtime.Infrastructure.DI;
using Runtime.Utilities.AssetsManager;
using Runtime.Utilities.CoroutinesManagement;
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
            container.RegisterAsSingle(CreateBrainsFactory);
            container.RegisterAsSingle(CreateAIBrainsContext);
            container.RegisterAsSingle(CreateMonoEntitiesFactory).NonLazy();
            container.RegisterAsSingle<IInputManager>(CreateMouseKeyboardInput);
        }

        private static MouseKeyboardInput CreateMouseKeyboardInput(DIContainer c)
        {
            return new MouseKeyboardInput(c.Resolve<ICoroutinesPerformer>());
        }

        private static EntitiesFactory CreateEntitiesFactory(DIContainer c)
        {
            return new EntitiesFactory(c);
        }

        private static BrainsFactory CreateBrainsFactory(DIContainer c)
        {
            return new BrainsFactory(c);
        }

        private static AIBrainsContext CreateAIBrainsContext(DIContainer c)
        {
            return new AIBrainsContext();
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