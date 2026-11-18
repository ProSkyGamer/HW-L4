#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Mono;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Common
{
    public class BodyColliderEntityRegistration : MonoEntityRegistrator
    {
        [SerializeField] private CapsuleCollider _capsuleCollider;

        public override void Register(Entity entity)
        {
            entity.AddBodyCollider(_capsuleCollider);
        }
    }
}