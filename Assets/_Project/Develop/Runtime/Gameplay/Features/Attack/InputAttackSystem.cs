#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Gameplay.Infrastracture.GameInput;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.Attack
{
    public class InputAttackSystem : IInitializableSystem, IUpdatableSystem
    {
        private ReactiveEvent _startAttackRequest;
        private readonly IInputManager _inputManager;

        public InputAttackSystem(IInputManager inputManager)
        {
            _inputManager = inputManager;
        }

        public void OnInit(Entity entity)
        {
            _startAttackRequest = entity.StartAttackRequest;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_inputManager.IsFiringKeyPressed)
                _startAttackRequest?.Invoke();
        }
    }
}