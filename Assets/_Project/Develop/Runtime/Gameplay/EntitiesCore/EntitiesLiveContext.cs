#region

using System;
using System.Collections.Generic;

#endregion

namespace Runtime.Gameplay.EntitiesCore
{
    public class EntitiesLiveContext : IDisposable
    {
        public event Action<Entity> Added;
        public event Action<Entity> Released;

        private readonly List<Entity> _entities = new();
        private readonly List<Entity> _releaseRequests = new();

        public IReadOnlyList<Entity> Entities => _entities;

        public void Add(Entity entity)
        {
            _entities.Add(entity);

            entity.Initialize();

            Added?.Invoke(entity);
        }

        public void Update(float deltaTime)
        {
            for (int i = 0; i < _entities.Count; i++)
                _entities[i].Update(deltaTime);

            foreach (Entity releaseRequest in _releaseRequests)
            {
                _entities.Remove(releaseRequest);
                releaseRequest.Dispose();
                Released?.Invoke(releaseRequest);
            }

            _releaseRequests.Clear();
        }

        public void Release(Entity entity)
        {
            _releaseRequests.Add(entity);
        }

        public void Dispose()
        {
            foreach (Entity entity in _entities)
            {
                entity.Dispose();
            }
        }
    }
}