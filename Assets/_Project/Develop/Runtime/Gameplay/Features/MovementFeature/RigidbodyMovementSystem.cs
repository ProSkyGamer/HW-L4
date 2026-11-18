#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Conditions;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.MovementFeature
{
    public class RigidbodyMovementSystem : IInitializableSystem, IUpdatableSystem
    {
        private ReactiveVariable<Vector3> _direction;
        private ReactiveVariable<float> _speed;
        private ReactiveVariable<float> _threshold;
        private ICompositeCondition _canMove;

        private Rigidbody _rigidbody;

        public void OnInit(Entity entity)
        {
            _direction = entity.MoveDirection;
            _speed = entity.MoveSpeed;
            _threshold = entity.MovementThreshold;
            _canMove = entity.CanMove;
            _rigidbody = entity.Rigidbody;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_canMove.Evaluate() == false)
                return;

            if (_direction.Value.magnitude <= _threshold.Value)
            {
                _rigidbody.velocity = Vector3.zero;

                return;
            }

            Vector3 moveVector = _direction.Value * _speed.Value;
            _rigidbody.velocity = moveVector;
        }
    }
}