#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Conditions;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Teleportation
{
    public class TeleportationSystem : IInitializableSystem, IUpdatableSystem
    {
        private ICompositeCondition _canTeleportNow;
        private ICompositeCondition _isTeleportAvailable;
        private ReactiveVariable<float> _teleportRange;
        private ReactiveEvent<Vector3> _teleportInitiatedEvent;
        private Transform _transform;

        private bool CanProcessTeleport => _isTeleportAvailable.Evaluate() && _canTeleportNow.Evaluate();

        public void OnInit(Entity entity)
        {
            _canTeleportNow = entity.CanTeleportNow;
            _isTeleportAvailable = entity.IsTeleportAvailable;
            _teleportRange = entity.TeleportRadius;
            _transform = entity.Transform;
            _teleportInitiatedEvent = entity.TeleportInitiatedEvent;
        }

        public void OnUpdate(float deltaTime)
        {
            if (CanProcessTeleport == false)
                return;

            Vector3 teleportationPosition = GetRandomPositionInRange(_transform.position, _teleportRange.Value);
            _transform.position = teleportationPosition;
            _teleportInitiatedEvent?.Invoke(teleportationPosition);
        }

        private Vector3 GetRandomPositionInRange(Vector3 position, float range)
        {
            Vector2 randomCirclePosition = Random.insideUnitCircle;
            Vector3 randomPosition = position + new Vector3(randomCirclePosition.x, 0f, randomCirclePosition.y) * range;

            return randomPosition;
        }
    }
}