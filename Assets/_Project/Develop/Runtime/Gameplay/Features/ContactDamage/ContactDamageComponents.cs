#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.ContactDamage
{
    public class BodyContactDamage : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }
}