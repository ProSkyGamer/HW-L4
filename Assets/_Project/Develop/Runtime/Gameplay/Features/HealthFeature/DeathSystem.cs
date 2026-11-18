#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Conditions;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.HealthFeature
{
    public class DeathSystem : IInitializableSystem, IUpdatableSystem
    {
        private ICompositeCondition _mustDie;
        private ReactiveVariable<bool> _isDead;

        public void OnInit(Entity entity)
        {
            _mustDie = entity.MustDie;
            _isDead = entity.IsDead;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_isDead.Value)
                return;

            if (_mustDie.Evaluate())
                _isDead.Value = true;
        }
    }
}