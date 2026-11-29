#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Features.TargetSelection;
using Runtime.Utilities.Reactive;
using Runtime.Utilities.StateMachine;

#endregion

namespace Runtime.Gameplay.Features.AI.States
{
    public class FindTargetState : State, IUpdatableState
    {
        private readonly ITargetSelector _targetSelector;
        private readonly EntitiesLiveContext _entitiesLiveContext;
        private readonly ReactiveVariable<Entity> _currentTarget;

        public FindTargetState(Entity entity, ITargetSelector targetSelector, EntitiesLiveContext entitiesLiveContext)
        {
            _targetSelector = targetSelector;
            _entitiesLiveContext = entitiesLiveContext;
            _currentTarget = entity.CurrentTarget;
        }

        public void Update(float deltaTime)
        {
            _targetSelector.TrySelectTargetFrom(_entitiesLiveContext.Entities, out Entity currentTarget);
            _currentTarget.Value = currentTarget;
        }
    }
}