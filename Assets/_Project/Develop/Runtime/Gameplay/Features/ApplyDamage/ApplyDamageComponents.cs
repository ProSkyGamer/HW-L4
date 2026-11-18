#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.ApplyDamage
{
    public class ApplyDamageRequest : IEntityComponent
    {
        public ReactiveEvent<float> Value;
    }
}