#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Mono;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Common
{
    public class CharacterControllerEntityRegistration : MonoEntityRegistrator
    {
        [SerializeField] private CharacterController _characterController;

        public override void Register(Entity entity)
        {
            entity.AddCharacterController(_characterController);
        }
    }
}