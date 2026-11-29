#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Conditions;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.MovementFeature
{
    public class MoveSpeed : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class MoveDirection : IEntityComponent
    {
        public ReactiveVariable<Vector3> Value;
    }

    public class MovementThreshold : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class RotationDirection : IEntityComponent
    {
        public ReactiveVariable<Vector3> Value;
    }

    public class RotationSpeed : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class CanMove : IEntityComponent
    {
        public ICompositeCondition Value;
    }

    public class CanRotate : IEntityComponent
    {
        public ICompositeCondition Value;
    }

    public class IsMoving : IEntityComponent
    {
        public ReactiveVariable<bool> Value;
    }

    public class IsRotating : IEntityComponent
    {
        public ReactiveVariable<bool> Value;
    }

    public class IsMovementInputAllowed : IEntityComponent
    {
        public ICompositeCondition Value;
    }

    public class IsRotationInputAllowed : IEntityComponent
    {
        public ICompositeCondition Value;
    }

    public class RotationSensitivity : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }
}