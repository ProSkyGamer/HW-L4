#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Conditions;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.HealthFeature
{
    public class CurrentHealth : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class MaxHealth : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class IsDead : IEntityComponent
    {
        public ReactiveVariable<bool> Value;
    }

    public class MustDie : IEntityComponent
    {
        public ICompositeCondition Value;
    }

    public class MustSelfRelease : IEntityComponent
    {
        public ICompositeCondition Value;
    }

    public class SelfReleaseInitialTime : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class SelfReleaseCurrentTime : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class IsInSelfReleaseProcess : IEntityComponent
    {
        public ReactiveVariable<bool> Value;
    }
}