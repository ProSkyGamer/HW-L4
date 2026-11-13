#region

using Runtime.Gameplay.EntitiesCore.Mono;
using Runtime.Gameplay.Features.MovementFeature;
using Runtime.Infrastructure.DI;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.EntitiesCore
{
    public class EntitiesFactory
    {
        private readonly DIContainer _container;
        private readonly EntitiesLiveContext _entitiesLiveContext;
        private readonly MonoEntitiesFactory _monoEntitiesFactory;

        public EntitiesFactory(DIContainer container)
        {
            _container = container;

            _entitiesLiveContext = _container.Resolve<EntitiesLiveContext>();
            _monoEntitiesFactory = _container.Resolve<MonoEntitiesFactory>();
        }

        public Entity CreateCharacterControllerEntity(Vector3 position)
        {
            Entity entity = CreateEmpty();

            _monoEntitiesFactory.Create(entity, position, "Entities/CharacterControllerEntity");

            entity.AddMoveDirection()
                .AddMoveSpeed(new ReactiveVariable<float>(10))
                .AddMovementThreshold(new ReactiveVariable<float>(0.05f))
                .AddRotationDirection()
                .AddRotationSpeed(new ReactiveVariable<float>(300f));

            entity
                .AddSystem(new CharacterControllerMovementSystem())
                .AddSystem(new TransformRotationSystem());

            _entitiesLiveContext.Add(entity);

            return entity;
        }

        public Entity CreateRigidbodyEntity(Vector3 position)
        {
            Entity entity = CreateEmpty();

            _monoEntitiesFactory.Create(entity, position, "Entities/RigidbodyEntity");

            entity.AddMoveDirection()
                .AddMoveSpeed(new ReactiveVariable<float>(10))
                .AddMovementThreshold(new ReactiveVariable<float>(0.05f))
                .AddRotationDirection()
                .AddRotationSpeed(new ReactiveVariable<float>(300f));

            entity
                .AddSystem(new RigidbodyMovementSystem())
                .AddSystem(new RigidbodyRotationSystem());

            _entitiesLiveContext.Add(entity);

            return entity;
        }

        private static Entity CreateEmpty()
        {
            Entity entity = new();

            return entity;
        }
    }
}