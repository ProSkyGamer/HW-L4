#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;
using Runtime.Utilities.StateMachine;
using UnityEngine;
using Random = UnityEngine.Random;

#endregion

namespace Runtime.Gameplay.Features.AI.States
{
    public class AroundTargetTeleportState : State, IUpdatableState
    {
        private readonly ReactiveEvent<Vector3> _teleportRequest;
        private readonly ReactiveVariable<Entity> _target;
        private readonly ReactiveVariable<float> _minDistanceToTarget;
        private readonly ReactiveVariable<float> _aroundTargetMaxDistance;

        public AroundTargetTeleportState(Entity entity)
        {
            _teleportRequest = entity.TeleportRequest;
            _target = entity.CurrentTarget;
            _minDistanceToTarget = entity.TeleportMinDistanceToTarget;
            _aroundTargetMaxDistance = entity.TeleportAroundTargetMaxDistance;
        }

        public override void Enter()
        {
            base.Enter();

            if (_target.Value == null)
                return;

            Vector3 position = GetRandomPositionAroundTarget(_target.Value.Transform.position, _minDistanceToTarget.Value, _aroundTargetMaxDistance.Value);

            _teleportRequest?.Invoke(position);
        }

        public void Update(float deltaTime)
        {
        }

        private Vector3 GetRandomPositionAroundTarget(Vector3 target, float minRadius, float maxRadius)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float radius = Mathf.Sqrt(Random.Range(minRadius * minRadius, maxRadius * maxRadius));

            Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;

            return target + offset;
        }
    }
}
