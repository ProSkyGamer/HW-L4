#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Gameplay.Features.Team;
using Runtime.Utilities;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.Contacts
{
    public class OtherTeamTouchDetectionSystem : IInitializableSystem,
        IUpdatableSystem
    {
        private Buffer<Entity> _contacts;
        private ReactiveVariable<bool> _isTouchingAnotherTeam;
        private ReactiveVariable<Teams> _sourceTeam;

        public void OnInit(Entity entity)
        {
            _contacts = entity.BodyContactEntitiesBuffer;
            _isTouchingAnotherTeam = entity.IsTouchingOtherTeam;
            _sourceTeam = entity.EntityTeam;
        }

        public void OnUpdate(float deltaTime)
        {
            for (int i = 0; i < _contacts.Count; i++)
            {
                Entity contact = _contacts.Items[i];

                if (contact.TryGetEntityTeam(out ReactiveVariable<Teams> anotherTeam))
                    if (_sourceTeam.Value != anotherTeam.Value)
                    {
                        _isTouchingAnotherTeam.Value = true;

                        return;
                    }
            }

            _isTouchingAnotherTeam.Value = false;
        }
    }
}