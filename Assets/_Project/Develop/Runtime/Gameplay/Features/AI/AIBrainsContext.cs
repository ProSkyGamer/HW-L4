#region

using System.Collections.Generic;
using Runtime.Gameplay.EntitiesCore;

#endregion

namespace Runtime.Gameplay.Features.AI.States
{
    public class AIBrainsContext
    {
        private class EntityToBrain
        {
            public readonly Entity Entity;
            public IBrain Brain;

            public EntityToBrain(Entity entity, IBrain brain)
            {
                Entity = entity;
                Brain = brain;
            }
        }

        private readonly List<EntityToBrain> _entityToBrains = new();

        public void SetFor(Entity entity, IBrain brain)
        {
            foreach (EntityToBrain entityToBrain in _entityToBrains)
            {
                if (entity == entityToBrain.Entity)
                {
                    entityToBrain.Brain.Disable();
                    entityToBrain.Brain.Dispose();
                    entityToBrain.Brain = brain;
                    entityToBrain.Brain.Enable();

                    return;
                }
            }

            _entityToBrains.Add(new EntityToBrain(entity, brain));
            brain.Enable();
        }

        public void Update(float deltaTime)
        {
            for (int i = 0; i < _entityToBrains.Count; i++)
            {
                if (_entityToBrains[i].Entity.IsInit == false)
                {
                    int lastIndex = _entityToBrains.Count - 1;

                    _entityToBrains[i].Brain.Dispose();

                    _entityToBrains[i] = _entityToBrains[lastIndex];
                    _entityToBrains.RemoveAt(lastIndex);
                    i--;

                    continue;
                }

                _entityToBrains[i].Brain.Update(deltaTime);
            }
        }
    }
}