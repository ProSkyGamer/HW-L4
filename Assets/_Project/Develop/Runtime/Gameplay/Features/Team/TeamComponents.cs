#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.Team
{
    public class EntityTeam : IEntityComponent
    {
        public ReactiveVariable<Teams> Value;
    }
}