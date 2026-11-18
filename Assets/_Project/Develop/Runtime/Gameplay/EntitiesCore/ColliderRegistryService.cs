#region

using System.Collections.Generic;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.EntitiesCore
{
    public class ColliderRegistryService
    {
        private readonly Dictionary<Collider, Entity> _entities = new();

        public void Register(Collider collider, Entity entity)
        {
            _entities.Add(collider, entity);
        }

        public void Unregister(Collider collider)
        {
            if (_entities.ContainsKey(collider) == false)
                return;

            _entities.Remove(collider);
        }

        public Entity GetBy(Collider collider)
        {
            if (_entities.TryGetValue(collider, out Entity entity) == false)
                return null;

            return entity;
        }
    }
}