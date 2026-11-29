#region

using Runtime.Gameplay.EntitiesCore.Mono;
using Runtime.Gameplay.Features.ApplyDamage;
using Runtime.Gameplay.Features.Attack;
using Runtime.Gameplay.Features.Attack.Shoot;
using Runtime.Gameplay.Features.ContactDamage;
using Runtime.Gameplay.Features.Contacts;
using Runtime.Gameplay.Features.Energy;
using Runtime.Gameplay.Features.HealthFeature;
using Runtime.Gameplay.Features.MovementFeature;
using Runtime.Gameplay.Features.RadiusTakeDamage;
using Runtime.Gameplay.Features.Team;
using Runtime.Gameplay.Features.Teleportation;
using Runtime.Gameplay.Infrastracture.GameInput;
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
        private readonly IInputManager _inputManager;

        public EntitiesFactory(DIContainer container)
        {
            _container = container;

            _entitiesLiveContext = _container.Resolve<EntitiesLiveContext>();
            _monoEntitiesFactory = _container.Resolve<MonoEntitiesFactory>();
            _colliderRegistryService = _container.Resolve<ColliderRegistryService>();
            _inputManager = _container.Resolve<IInputManager>();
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
                .AddContactLayerMask(Layers.DefaultLayerMask)
                ;

            ICompositeCondition canMove = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value == false));

            ICompositeCondition canRotate = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value == false));

            ICompositeCondition canStartAttack = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value == false))
                .Add(new FuncCondition(() => entity.InAttackProcess.Value == false))
                .Add(new FuncCondition(() => entity.IsMoving.Value == false))
                .Add(new FuncCondition(() => entity.InAttackCooldown.Value == false));

            ICompositeCondition mustCancelAttack = new CompositeCondition(LogicOperation.Or)
                .Add(new FuncCondition(() => entity.IsDead.Value))
                .Add(new FuncCondition(() => entity.IsMoving.Value));

            ICompositeCondition isMovementInputAllowed = new CompositeCondition()
                .Add(new FuncCondition(() => true));

            ICompositeCondition isRotationInputAllowed = new CompositeCondition()
                .Add(new FuncCondition(() => entity.InAttackProcess.Value == false));

            entity
                .AddCanMove(canMove)
                .AddCanRotate(canRotate)
                .AddCanStartAttack(canStartAttack)
                .AddMustCancelAttack(mustCancelAttack)
                .AddIsMovementInputAllowed(isMovementInputAllowed)
                .AddIsRotationInputAllowed(isRotationInputAllowed)
                .AddRotationSensitivity(new ReactiveVariable<float>(.05f))
                ;

            entity
                .AddSystem(new MovementInputController(_inputManager))
                .AddSystem(new RotationInputController(_inputManager))
                .AddSystem(new InputAttackSystem(_inputManager))
                ;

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
            AddAttackSystemTo(entity);

            entity
                .AddContactLayerMask(Layers.DefaultLayerMask)
                .AddFlatRegenerationEnergyAmount(new ReactiveVariable<int>(1))
                .AddEnergyCostPerTeleport(new ReactiveVariable<int>(25))
                .AddTargetSelectionRadius(new ReactiveVariable<float>(15f))
                .AddCurrentTarget()
                .AddReservedEnergyPercentage(new ReactiveVariable<float>(.4f))
                .AddAroundTargetTeleportMinSwitchDistance(new ReactiveVariable<float>(10f))
                .AddTargetedTeleportSpreadAngle(new ReactiveVariable<float>(60f))
                .AddTeleportMinDistanceToTarget(new ReactiveVariable<float>(2f))
                .AddTeleportAroundTargetMaxDistance(new ReactiveVariable<float>(3.5f))
                ;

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

            return entity;
        }

        private void AddRigidbodyMovementRotationSystemTo(Entity entity)
        {
            entity
                .AddMoveDirection()
                .AddMoveSpeed(new ReactiveVariable<float>(10))
                .AddRotationSpeed(new ReactiveVariable<float>(300f))
                .AddMovementThreshold(new ReactiveVariable<float>(0.05f))
                .AddRotationDirection()
                .AddIsMoving()
                ;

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
                .AddRotationDirection()
                .AddIsMoving()
                ;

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

        public Entity CreateProjectile(Vector3 position, Vector3 direction, float damage, Entity owner)
        {
            Entity entity = CreateEmpty();

            _monoEntitiesFactory.Create(entity, position, "Entities/Projectile");

            entity.AddMoveDirection(new ReactiveVariable<Vector3>(direction))
                .AddMovementThreshold(new ReactiveVariable<float>(.05f))
                .AddMoveSpeed(new ReactiveVariable<float>(10))
                .AddRotationDirection()
                .AddRotationSpeed(new ReactiveVariable<float>(9000f))
                .AddIsDead()
                .AddContactLayerMask(Layers.EntitiesLayerMask | Layers.EnviromentLayerMask)
                .AddBodyContactCollidersBuffer(new Buffer<Collider>(64))
                .AddBodyContactEntitiesBuffer(new Buffer<Entity>(64))
                .AddBodyContactDamage(new ReactiveVariable<float>(damage))
                .AddDeathMaskLayer(Layers.EntitiesLayerMask)
                .AddIsTouchingDeathMask()
                .AddEntityTeam(new ReactiveVariable<Teams>(owner.EntityTeam.Value))
                .AddIsTouchingOtherTeam();

            ICompositeCondition canMove = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value == false));

            ICompositeCondition canRotate = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value == false));

            ICompositeCondition mustDie = new CompositeCondition(LogicOperation.Or)
                .Add(new FuncCondition(() => entity.IsTouchingDeathMask.Value))
                .Add(new FuncCondition(() => entity.IsTouchingOtherTeam.Value));

            ICompositeCondition mustSelfRealise = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value));

            entity.AddCanMove(canMove)
                .AddCanRotate(canRotate)
                .AddMustDie(mustDie)
                .AddMustSelfRelease(mustSelfRealise);

            entity.AddSystem(new RigidbodyMovementSystem())
                .AddSystem(new RigidbodyRotationSystem())
                .AddSystem(new BodyContactColliderDetectionSystem())
                .AddSystem(new BodyContactEntitiesConversionSystem(_colliderRegistryService))
                .AddSystem(new DealDamageOnContactSystem())
                .AddSystem(new DeathMaskTouchDetectionSystem())
                .AddSystem(new OtherTeamTouchDetectionSystem())
                .AddSystem(new DeathSystem())
                .AddSystem(new SelfReleaseSystem(_entitiesLiveContext));

            _entitiesLiveContext.Add(entity);

            return entity;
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
                .AddTeleportInitiatedEvent()
                .AddRandomTeleportRequest()
                .AddTargetedTeleportRequest()
                .AddAroundTargetTeleportRequest()
                ;

            ICompositeCondition canTeleportNow = new CompositeCondition()
                .Add(new FuncCondition(() => entity.TeleportationCurrentCooldown.Value <= 0));

            entity
                .AddCanTeleportNow(canTeleportNow);

            entity
                .AddSystem(new TeleportationCooldownProcessSystem())
                .AddSystem(new RandomTeleportationSystem())
                .AddSystem(new TargetedTeleportationSystem())
                .AddSystem(new AroundTargetTeleportationSystem())
                ;
        }

        private void AddAttackSystemTo(Entity entity)
        {
            entity
                .AddAttackProcessInitialTime(new ReactiveVariable<float>(3f))
                .AddAttackProcessCurrentTime()
                .AddInAttackProcess()
                .AddStartAttackRequest()
                .AddStartAttackEvent()
                .AddEndAttackEvent()
                .AddAttackDelayTime(new ReactiveVariable<float>(2f))
                .AddAttackDelayEndEvent()
                .AddInstantAttackDamage(new ReactiveVariable<float>(25f))
                .AddAttackCancelledEvent()
                .AddAttackCooldownInitialTime(new ReactiveVariable<float>(3f))
                .AddAttackCooldownCurrentTime()
                .AddInAttackCooldown()
                ;

            entity
                .AddSystem(new AttackCancelSystem())
                .AddSystem(new StartAttackSystem())
                .AddSystem(new AttackProcessTimerSystem())
                .AddSystem(new AttackDelayEndTriggerSystem())
                .AddSystem(new EndAttackSystem())
                .AddSystem(new AttackCooldownTimerSystem())
                .AddSystem(new InstantShootSystem(this))
                ;
        }

        private static Entity CreateEmpty()
        {
            Entity entity = new();

            return entity;
        }
    }
}