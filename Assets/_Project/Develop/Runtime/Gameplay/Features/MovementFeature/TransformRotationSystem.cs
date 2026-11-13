#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.MovementFeature
{
    public class TransformRotationSystem : IInitializableSystem, IUpdatableSystem
    {
        private ReactiveVariable<Vector3> _direction;
        private ReactiveVariable<float> _speed;
        private Transform _transform;

        public void OnInit(Entity entity)
        {
            _direction = entity.RotationDirection;
            _speed = entity.RotationSpeed;
            _transform = entity.Transform;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_direction.Value == Vector3.zero)
                return;

            if (_direction.Value == _transform.forward)
                return;

            Quaternion rotationDirection = Quaternion.LookRotation(_direction.Value);
            float step = deltaTime * _speed.Value;

            Quaternion applyRotation = Quaternion.RotateTowards(_transform.rotation, rotationDirection, step);

            _transform.rotation = applyRotation;
        }
    }
}