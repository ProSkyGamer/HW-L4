#region

using System.Collections.Generic;
using System.Linq;
using Runtime.Gameplay.Features.Team;
using Runtime.Utilities;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.EntitiesCore
{
    public class EntitiesHelper
    {
        public static void RemoveFromContacts<T>(Buffer<T> buffer, params T[] exclude)
        {
            List<int> indexesToRemove = new();

            for (int i = 0; i < buffer.Count; i++)
                if (exclude.Contains(buffer.Items[i]))
                {
                    indexesToRemove.Add(i);

                    break;
                }

            foreach (int i in indexesToRemove)
            {
                for (int j = i; j < buffer.Count - 1; j++)
                    buffer.Items[i] = buffer.Items[i + 1];

                buffer.Count--;
            }
        }

        public static void ConvertCollidersToEntities(ColliderRegistryService colliderRegistryService, Buffer<Collider> colliders,
            Buffer<Entity> entities)
        {
            entities.Count = 0;

            for (int i = 0; i < colliders.Count; i++)
            {
                Collider collider = colliders.Items[i];
                Entity entity = colliderRegistryService.GetBy(collider);

                if (entity != null)
                {
                    entities.Items[entities.Count] = entity;
                    entities.Count++;
                }
            }
        }

        public static void DealDamageTo(Entity toEntity, Entity fromEntity, float damage)
        {
            if (toEntity.TryGetEntityTeam(out ReactiveVariable<Teams> toEntityTeam) &&
                fromEntity.TryGetEntityTeam(out ReactiveVariable<Teams> fromEntityTeam))
                if (toEntityTeam.Value == fromEntityTeam.Value)
                    return;

            if (toEntity.TryGetApplyDamageRequest(out ReactiveEvent<float> toEntityApplyDamageRequest))
                toEntityApplyDamageRequest?.Invoke(damage);
        }
    }
}