#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Conditions;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.MovementFeature
{
    public class RigidbodyRotationSystem : IInitializableSystem, IUpdatableSystem
    {
        private ReactiveVariable<Vector3> _direction;
        private ReactiveVariable<float> _speed;
        private Rigidbody _rigidbody;
        private ICompositeCondition _canRotate;

        public void OnInit(Entity entity)
        {
            _canRotate = entity.CanRotate;
            _direction = entity.RotationDirection;
            _speed = entity.RotationSpeed;
            _rigidbody = entity.Rigidbody;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_canRotate.Evaluate() == false)
                return;

            if (_direction.Value == Vector3.zero)
                return;

            Quaternion rotationDirection = Quaternion.LookRotation(_direction.Value);

            if (rotationDirection == _rigidbody.rotation)
                return;

            float step = deltaTime * _speed.Value;

            Quaternion applyRotation = Quaternion.RotateTowards(_rigidbody.rotation, rotationDirection, step);
            _rigidbody.MoveRotation(applyRotation);
        }
    }
}