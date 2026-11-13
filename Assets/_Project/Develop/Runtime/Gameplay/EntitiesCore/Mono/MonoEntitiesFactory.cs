#region

using System;
using System.Collections.Generic;
using Runtime.Infrastructure.DI;
using Runtime.Utilities.AssetsManager;
using UnityEngine;
using Object = UnityEngine.Object;

#endregion

namespace Runtime.Gameplay.EntitiesCore.Mono
{
    public class MonoEntitiesFactory : IInitializable, IDisposable
    {
        private readonly ResourcesAssetsLoader _resourcesAssetsLoader;
        private readonly EntitiesLiveContext _entitiesLiveContext;

        private readonly Dictionary<Entity, MonoEntity> _entities = new();

        public MonoEntitiesFactory(ResourcesAssetsLoader resourcesAssetsLoader, EntitiesLiveContext entitiesLiveContext)
        {
            _resourcesAssetsLoader = resourcesAssetsLoader;
            _entitiesLiveContext = entitiesLiveContext;
        }

        public void Initialize()
        {
            _entitiesLiveContext.Released += OnEntityReleased;
        }

        private void OnEntityReleased(Entity entity)
        {
            CleanFor(entity);

            _entities.Remove(entity);
        }

        private void CleanFor(Entity entity)
        {
            MonoEntity monoEntity = _entities[entity];
            monoEntity.Cleanup(entity);
            Object.Destroy(monoEntity);
        }

        public MonoEntity Create(Entity entity, Vector3 position, string path)
        {
            MonoEntity prefab = _resourcesAssetsLoader.Load<MonoEntity>(path);

            MonoEntity viewInstance = Object.Instantiate(prefab, position, Quaternion.identity, null);

            viewInstance.Setup(entity);

            _entities.Add(entity, viewInstance);

            return viewInstance;
        }

        public void Dispose()
        {
            _entitiesLiveContext.Released -= OnEntityReleased;

            foreach (Entity entity in _entities.Keys)
            {
                CleanFor(entity);
            }

            _entities.Clear();
        }
    }
}