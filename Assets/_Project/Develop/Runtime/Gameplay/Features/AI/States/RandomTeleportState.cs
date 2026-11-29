#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Conditions;
using Runtime.Utilities.Reactive;
using Runtime.Utilities.StateMachine;

#endregion

namespace Runtime.Gameplay.Features.AI.States
{
    public class RandomTeleportState : State, IUpdatableState
    {
        // я вижу, что этот, что другой телепортационный стейт идентичны
        // и стоило бы наверное прокидывать сам ивент извне
        // но я уже оставлю так это, чисто для большей читаемости
        // если что это не так уж и сложно зарефакторить в один общий класс

        private readonly ReactiveEvent _teleportRequest;
        private readonly ICompositeCondition _canTeleportNow;
        private readonly ICompositeCondition _isTeleportAvailable;

        private bool CanProcessTeleport => _isTeleportAvailable.Evaluate() && _canTeleportNow.Evaluate();

        public RandomTeleportState(Entity entity)
        {
            _teleportRequest = entity.RandomTeleportRequest;
            _canTeleportNow = entity.CanTeleportNow;
            _isTeleportAvailable = entity.IsTeleportAvailable;
        }

        public void Update(float deltaTime)
        {
            if (CanProcessTeleport == false)
                return;

            _teleportRequest?.Invoke();
        }
    }
}