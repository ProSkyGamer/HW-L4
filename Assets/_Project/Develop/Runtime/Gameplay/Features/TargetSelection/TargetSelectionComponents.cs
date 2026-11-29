#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.TargetSelection
{
    public class TargetSelectionRadius : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class CurrentTarget : IEntityComponent
    {
        public ReactiveVariable<Entity> Value;
    }
}