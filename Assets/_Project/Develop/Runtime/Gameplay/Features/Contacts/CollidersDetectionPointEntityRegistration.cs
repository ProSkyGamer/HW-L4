#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Mono;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Contacts
{
    public class CollidersDetectionPointEntityRegistration : MonoEntityRegistrator
    {
        [SerializeField] private Transform _detectionPoint;

        public override void Register(Entity entity)
        {
            entity.AddCollidersDetectionPoint(new ReactiveVariable<Transform>(_detectionPoint));
        }
    }
}