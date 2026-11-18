#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.RadiusTakeDamage
{
    public class DealAoEDamageRequest : IEntityComponent
    {
        public ReactiveEvent<float> Value;
    }

    public class AoEDamageMultiplier : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }
}