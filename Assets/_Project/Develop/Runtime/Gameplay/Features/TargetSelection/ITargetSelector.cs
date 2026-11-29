#region

using System.Collections.Generic;
using Runtime.Gameplay.EntitiesCore;

#endregion

namespace Runtime.Gameplay.Features.TargetSelection
{
    public interface ITargetSelector
    {
        public bool TrySelectTargetFrom(IEnumerable<Entity> entities, out Entity foundTarget);
    }
}