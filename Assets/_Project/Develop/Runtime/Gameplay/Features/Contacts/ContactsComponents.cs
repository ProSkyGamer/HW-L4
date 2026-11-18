#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Contacts
{
    public class BodyContactCollidersBuffer : IEntityComponent
    {
        public Buffer<Collider> Value;
    }

    public class BodyContactEntitiesBuffer : IEntityComponent
    {
        public Buffer<Entity> Value;
    }

    public class ContactLayerMask : IEntityComponent
    {
        public LayerMask Value;
    }

    public class CollidersDetectionRadius : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class CollidersDetectionPoint : IEntityComponent
    {
        public ReactiveVariable<Transform> Value;
    }

    public class RadiusContactCollidersBuffer : IEntityComponent
    {
        public Buffer<Collider> Value;
    }

    public class RadiusContactEntitiesBuffer : IEntityComponent
    {
        public Buffer<Entity> Value;
    }
}