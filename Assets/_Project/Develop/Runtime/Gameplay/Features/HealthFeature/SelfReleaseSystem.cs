#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Conditions;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.HealthFeature
{
    public class SelfReleaseSystem : IInitializableSystem, IUpdatableSystem
    {
        private Entity _entity;
        private ICompositeCondition _mustSelfRelease;
        private readonly EntitiesLiveContext _entitiesLiveContext;

        public SelfReleaseSystem(EntitiesLiveContext entitiesLiveContext)
        {
            _entitiesLiveContext = entitiesLiveContext;
        }

        public void OnInit(Entity entity)
        {
            _entity = entity;
            _mustSelfRelease = entity.MustSelfRelease;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_mustSelfRelease.Evaluate())
            {
                Debug.Log("self released");
                _entitiesLiveContext.Release(_entity);
            }
        }
    }
}