#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Gameplay.Infrastracture.GameInput;
using Runtime.Utilities.Conditions;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.MovementFeature
{
    public class RotationInputController : IInitializableSystem, IUpdatableSystem
    {
        private readonly IInputManager _inputManager;
        private ReactiveVariable<Vector3> _rotationDirection;
        private ReactiveVariable<float> _sensitivity;

        private ICompositeCondition _isRotationInputAllowed;

        public RotationInputController(IInputManager inputManager)
        {
            _inputManager = inputManager;
        }

        public void OnInit(Entity entity)
        {
            _rotationDirection = entity.RotationDirection;
            _isRotationInputAllowed = entity.IsRotationInputAllowed;
            _sensitivity = entity.RotationSensitivity;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_isRotationInputAllowed.Evaluate() == false)
                return;

            if (_inputManager.IsRotationKeyPressed == false)
                return;

            float angle = -_inputManager.MouseDelta.x * _sensitivity.Value;

            if (_rotationDirection.Value == Vector3.zero)
                _rotationDirection.Value = Vector3.forward;

            _rotationDirection.Value = (Quaternion.Euler(0f, angle, 0f) * _rotationDirection.Value).normalized;
        }
    }
}