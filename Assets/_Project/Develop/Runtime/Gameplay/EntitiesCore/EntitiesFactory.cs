#region

using Runtime.Gameplay.EntitiesCore.Mono;
using Runtime.Gameplay.Features.ApplyDamage;
using Runtime.Gameplay.Features.Contacts;
using Runtime.Gameplay.Features.Energy;
using Runtime.Gameplay.Features.HealthFeature;
using Runtime.Gameplay.Features.MovementFeature;
using Runtime.Gameplay.Features.RadiusTakeDamage;
using Runtime.Gameplay.Features.Teleportation;
using Runtime.Infrastructure.DI;
using Runtime.Utilities;
using Runtime.Utilities.Conditions;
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
        private readonly ColliderRegistryService _colliderRegistryService;

        public EntitiesFactory(DIContainer container)
        {
            _container = container;

            _entitiesLiveContext = _container.Resolve<EntitiesLiveContext>();
            _monoEntitiesFactory = _container.Resolve<MonoEntitiesFactory>();
            _colliderRegistryService = _container.Resolve<ColliderRegistryService>();
        }

        public Entity CreateRigidbodyEntity(Vector3 position)
        {
            Entity entity = CreateEmpty();

            _monoEntitiesFactory.Create(entity, position, "Entities/RigidbodyEntity");

            AddRigidbodyMovementRotationSystemTo(entity);
            AddHealthSystemTo(entity);
            AddRadiusDetectionTo(entity);
            AddAoEDamageSystemTo(entity);

            entity
                .AddContactLayerMask(1 << LayerMask.NameToLayer("Default"));

            ICompositeCondition canMove = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value == false));

            ICompositeCondition canRotate = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value == false));

            entity
                .AddCanMove(canMove)
                .AddCanRotate(canRotate);

            _entitiesLiveContext.Add(entity);

            return entity;
        }

        public Entity CreateGhostEntity(Vector3 position)
        {
            Entity entity = CreateEmpty();

            _monoEntitiesFactory.Create(entity, position, "Entities/GhostEntity");

            AddHealthSystemTo(entity);
            AddEnergySystemTo(entity);
            AddRadiusDetectionTo(entity);
            AddAoEDamageSystemTo(entity);
            AddTeleportationSystemTo(entity);

            entity
                .AddContactLayerMask(1 << LayerMask.NameToLayer("Default"))
                .AddFlatRegenerationEnergyAmount(new ReactiveVariable<int>(50))
                .AddEnergyCostPerTeleport(new ReactiveVariable<int>(25));

            // вот я щас сижу тут и думаю
            // вот я вынесу сейчас в метод регенерацию энергии
            // но логично было бы тогда добавить проверку на то мертв ли он
            // но если допустим у него не будет системы смерти?
            // добавить проверку по типу HasComponentIsDead? или чисто два разных метода под это сделать?
            // типо один в котором есть хп, другой в котром нет?
            // решил передавать просто эти условия напрямую в функцию, как будто так лучше всего
            // потому что иначе слишком грязно будет получаться что в том, что в другом случае
            // P.S. решил вообще не добавлять условия, только если они прям локальные для системы
            // как-будто такой комбинированные подход самый лучший

            // к слову вопрос, как лучше передавать параметры во все эти методы?
            // заводить отдельные конфиги под каждую систему
            // и составлять конфиги персонажей из наборов таких конфигов?
            // или лучше чисто их переменными передавать
            // пока писал, понял, что первый вариант (с конфигами) звучит логичнее если честно
            // как-будто он более практичный

            ICompositeCondition isEnergyRegenerationAvailable = new CompositeCondition()
                .Add(new FuncCondition(() => entity.CurrentEnergy.Value < entity.MaxEnergy.Value))
                .Add(new FuncCondition(() => entity.IsDead.Value == false));

            ICompositeCondition isTeleportationAvailable = new CompositeCondition()
                .Add(new FuncCondition(() => entity.CurrentEnergy.Value >= entity.EnergyCostPerTeleport.Value))
                .Add(new FuncCondition(() => entity.IsDead.Value == false));

            entity
                .AddIsEnergyRegenerationAvailable(isEnergyRegenerationAvailable)
                .AddIsTeleportAvailable(isTeleportationAvailable);

            entity
                .AddSystem(new EnergyConsumptionOnTeleportSystem())
                .AddSystem(new DealAoEDamageOnTeleportSystem());

            _entitiesLiveContext.Add(entity);

            Debug.Log($"{entity.CurrentEnergy.Value}");

            return entity;
        }

        private void AddRigidbodyMovementRotationSystemTo(Entity entity)
        {
            entity
                .AddMoveDirection()
                .AddMoveSpeed(new ReactiveVariable<float>(10))
                .AddRotationSpeed(new ReactiveVariable<float>(300f))
                .AddMovementThreshold(new ReactiveVariable<float>(0.05f))
                .AddRotationDirection();

            entity
                .AddSystem(new RigidbodyMovementSystem())
                .AddSystem(new RigidbodyRotationSystem());
        }

        private void AddCharacterControllerMovementRotationSystemTo(Entity entity)
        {
            entity
                .AddMoveDirection()
                .AddMoveSpeed(new ReactiveVariable<float>(10))
                .AddRotationSpeed(new ReactiveVariable<float>(300f))
                .AddMovementThreshold(new ReactiveVariable<float>(0.05f))
                .AddRotationDirection();

            entity
                .AddSystem(new CharacterControllerMovementSystem())
                .AddSystem(new TransformRotationSystem());
        }

        private void AddHealthSystemTo(Entity entity)
        {
            entity
                .AddCurrentHealth(new ReactiveVariable<float>(100))
                .AddMaxHealth(new ReactiveVariable<float>(100))
                .AddIsDead()
                .AddSelfReleaseInitialTime(new ReactiveVariable<float>(2f))
                .AddSelfReleaseCurrentTime()
                .AddIsInSelfReleaseProcess()
                .AddApplyDamageRequest();

            ICompositeCondition mustDie = new CompositeCondition()
                .Add(new FuncCondition(() => entity.CurrentHealth.Value <= 0));

            ICompositeCondition mustSelfRelease = new CompositeCondition()
                .Add(new FuncCondition(() => entity.SelfReleaseCurrentTime.Value <= 0))
                .Add(new FuncCondition(() => entity.IsInSelfReleaseProcess.Value));

            entity
                .AddMustDie(mustDie)
                .AddMustSelfRelease(mustSelfRelease);

            entity
                .AddSystem(new ApplyDamageSystem())
                .AddSystem(new DeathSystem())
                .AddSystem(new SelfReleaseCountdownSystem())
                .AddSystem(new SelfReleaseSystem(_entitiesLiveContext));
        }

        private void AddRadiusDetectionTo(Entity entity)
        {
            entity
                .AddCollidersDetectionRadius(new ReactiveVariable<float>(50f))
                .AddRadiusContactCollidersBuffer(new Buffer<Collider>(64))
                .AddRadiusContactEntitiesBuffer(new Buffer<Entity>(64));

            entity
                .AddSystem(new RadiusColliderContactDetectionSystem())
                .AddSystem(new RadiusEntityConversionSystem(_colliderRegistryService));
        }

        private void AddAoEDamageSystemTo(Entity entity)
        {
            entity
                .AddDealAoEDamageRequest()
                .AddAoEDamageMultiplier(new ReactiveVariable<float>(50f));

            entity
                .AddSystem(new DealDamageInAoESystem());
        }

        private void AddEnergySystemTo(Entity entity)
        {
            entity
                .AddMaxEnergy(new ReactiveVariable<int>(100))
                .AddCurrentEnergy()
                .AddEnergyRegenerationInitialCooldown(new ReactiveVariable<float>(2.5f))
                .AddEnergyRegenerationCurrentCooldown(new ReactiveVariable<float>(2.5f))
                .AddEnergyRegeneratedEvent();

            ICompositeCondition canRegenerateEnergyNow = new CompositeCondition()
                .Add(new FuncCondition(() => entity.EnergyRegenerationCurrentCooldown.Value <= 0f));

            entity
                .AddCanRegenerateEnergyNow(canRegenerateEnergyNow);

            entity
                .AddSystem(new EnergyRegenerationProcessTimerSystem())
                .AddSystem(new EnergyRegenerationSystem());
        }

        private void AddTeleportationSystemTo(Entity entity)
        {
            entity
                .AddTeleportRadius(new ReactiveVariable<float>(5f))
                .AddTeleportInitialCooldown(new ReactiveVariable<float>(5f))
                .AddTeleportationCurrentCooldown()
                .AddTeleportInitiatedEvent();

            ICompositeCondition canTeleportNow = new CompositeCondition()
                .Add(new FuncCondition(() => entity.TeleportationCurrentCooldown.Value <= 0));

            entity
                .AddCanTeleportNow(canTeleportNow);

            entity
                .AddSystem(new TeleportationCooldownProcessSystem())
                .AddSystem(new TeleportationSystem());
        }

        private static Entity CreateEmpty()
        {
            Entity entity = new();

            return entity;
        }
    }
}