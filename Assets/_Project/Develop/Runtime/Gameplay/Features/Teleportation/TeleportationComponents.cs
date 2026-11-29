#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Conditions;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Teleportation
{
    public class TeleportRadius : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class TeleportInitialCooldown : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class TeleportationCurrentCooldown : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class TeleportInitiatedEvent : IEntityComponent
    {
        public ReactiveEvent<Vector3> Value;
    }

    public class IsTeleportAvailable : IEntityComponent
    {
        public ICompositeCondition Value;
    }

    public class CanTeleportNow : IEntityComponent
    {
        public ICompositeCondition Value;
    }

    public class RandomTeleportRequest : IEntityComponent
    {
        public ReactiveEvent Value;
    }

    public class TargetedTeleportRequest : IEntityComponent
    {
        public ReactiveEvent Value;
    }

    public class TargetedTeleportSpreadAngle : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class TeleportMinDistanceToTarget : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class TeleportAroundTargetMaxDistance : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class AroundTargetTeleportRequest : IEntityComponent
    {
        public ReactiveEvent Value;
    }

    public class AroundTargetTeleportMinSwitchDistance : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }
}