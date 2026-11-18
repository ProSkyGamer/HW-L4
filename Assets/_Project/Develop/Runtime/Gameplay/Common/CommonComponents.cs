#region

using Runtime.Gameplay.EntitiesCore;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Common
{
    public class RigidbodyComponent : IEntityComponent
    {
        public Rigidbody Value;
    }

    public class CharacterControllerComponent : IEntityComponent
    {
        public CharacterController Value;
    }

    public class TransformComponent : IEntityComponent
    {
        public Transform Value;
    }

    public class BodyCollider : IEntityComponent
    {
        public CapsuleCollider Value;
    }
}