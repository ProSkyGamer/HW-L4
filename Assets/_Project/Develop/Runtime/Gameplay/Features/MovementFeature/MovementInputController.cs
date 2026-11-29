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
    public class MovementInputController : IInitializableSystem, IUpdatableSystem
    {
        private readonly IInputManager _inputManager;
        private ReactiveVariable<Vector3> _movementDirection;

        private ICompositeCondition _isMovementInputAllowed;

        public MovementInputController(IInputManager inputManager)
        {
            _inputManager = inputManager;
        }

        public void OnInit(Entity entity)
        {
            _movementDirection = entity.MoveDirection;
            _isMovementInputAllowed = entity.IsMovementInputAllowed;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_isMovementInputAllowed.Evaluate() == false)
                return;

            _movementDirection.Value = _inputManager.MovementInput.normalized;
        }
    }
}