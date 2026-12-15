#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;
using Runtime.Utilities.StateMachine;
using UnityEngine;
using Random = UnityEngine.Random;

#endregion

namespace Runtime.Gameplay.Features.AI.States
{
    public class RandomTeleportState : State, IUpdatableState
    {
        private readonly ReactiveEvent<Vector3> _teleportRequest;
        private readonly ReactiveVariable<float> _teleportRadius;
        private readonly Transform _transform;

        public RandomTeleportState(Entity entity)
        {
            _teleportRequest = entity.TeleportRequest;
            _teleportRadius = entity.TeleportRadius;
            _transform = entity.Transform;
        }

        public override void Enter()
        {
            base.Enter();

            _teleportRequest?.Invoke(GetRandomPositionInRange(_transform.position, _teleportRadius.Value));
        }

        public void Update(float deltaTime)
        {
        }

        private Vector3 GetRandomPositionInRange(Vector3 position, float range)
        {
            Vector2 randomCirclePosition = Random.insideUnitCircle;

            return position + new Vector3(randomCirclePosition.x, 0f, randomCirclePosition.y) * range;
        }
    }
}
