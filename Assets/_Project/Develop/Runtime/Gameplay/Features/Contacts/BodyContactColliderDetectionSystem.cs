#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Contacts
{
    public class BodyContactColliderDetectionSystem : IInitializableSystem, IUpdatableSystem
    {
        private Buffer<Collider> _bodyContactsBuffer;
        private LayerMask _mask;
        private CapsuleCollider _body;

        public void OnInit(Entity entity)
        {
            _bodyContactsBuffer = entity.BodyContactCollidersBuffer;
            _mask = entity.ContactLayerMask;
            _body = entity.BodyCollider;
        }

        public void OnUpdate(float deltaTime)
        {
            _bodyContactsBuffer.Count = Physics.OverlapCapsuleNonAlloc(
                _body.bounds.min,
                _body.bounds.max,
                _body.radius,
                _bodyContactsBuffer.Items,
                _mask,
                QueryTriggerInteraction.Ignore);

            EntitiesHelper.RemoveFromContacts(_bodyContactsBuffer, _body);
        }
    }
}