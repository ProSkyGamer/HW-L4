#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Contacts
{
    public class RadiusColliderContactDetectionSystem : IInitializableSystem, IUpdatableSystem
    {
        private ReactiveVariable<float> _detectionRadius;
        private ReactiveVariable<Transform> _detectionPoint;
        private Buffer<Collider> _radiusContactCollidersBuffer;
        private LayerMask _layerMask;
        private CapsuleCollider _body;

        public void OnInit(Entity entity)
        {
            _detectionRadius = entity.CollidersDetectionRadius;
            _detectionPoint = entity.CollidersDetectionPoint;
            _radiusContactCollidersBuffer = entity.RadiusContactCollidersBuffer;
            _layerMask = entity.ContactLayerMask;
            _body = entity.BodyCollider;
        }

        public void OnUpdate(float deltaTime)
        {
            _radiusContactCollidersBuffer.Count = Physics.OverlapSphereNonAlloc(_detectionPoint.Value.position, _detectionRadius.Value,
                _radiusContactCollidersBuffer.Items, _layerMask,
                QueryTriggerInteraction.Ignore);

            EntitiesHelper.RemoveFromContacts(_radiusContactCollidersBuffer, _body);
        }
    }
}