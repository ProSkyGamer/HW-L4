namespace Runtime.Gameplay.EntitiesCore
{
	public partial class Entity
	{
		public Runtime.Gameplay.Features.Teleportation.TeleportRadius TeleportRadiusC => GetComponent<Runtime.Gameplay.Features.Teleportation.TeleportRadius>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> TeleportRadius => TeleportRadiusC.Value;

		public bool TryGetTeleportRadius(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Teleportation.TeleportRadius component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddTeleportRadius()
		{
			return AddComponent(new Runtime.Gameplay.Features.Teleportation.TeleportRadius() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddTeleportRadius(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Teleportation.TeleportRadius() {Value = value});
		}

		public Runtime.Gameplay.Features.Teleportation.TeleportInitialCooldown TeleportInitialCooldownC => GetComponent<Runtime.Gameplay.Features.Teleportation.TeleportInitialCooldown>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> TeleportInitialCooldown => TeleportInitialCooldownC.Value;

		public bool TryGetTeleportInitialCooldown(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Teleportation.TeleportInitialCooldown component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddTeleportInitialCooldown()
		{
			return AddComponent(new Runtime.Gameplay.Features.Teleportation.TeleportInitialCooldown() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddTeleportInitialCooldown(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Teleportation.TeleportInitialCooldown() {Value = value});
		}

		public Runtime.Gameplay.Features.Teleportation.TeleportationCurrentCooldown TeleportationCurrentCooldownC => GetComponent<Runtime.Gameplay.Features.Teleportation.TeleportationCurrentCooldown>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> TeleportationCurrentCooldown => TeleportationCurrentCooldownC.Value;

		public bool TryGetTeleportationCurrentCooldown(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Teleportation.TeleportationCurrentCooldown component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddTeleportationCurrentCooldown()
		{
			return AddComponent(new Runtime.Gameplay.Features.Teleportation.TeleportationCurrentCooldown() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddTeleportationCurrentCooldown(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Teleportation.TeleportationCurrentCooldown() {Value = value});
		}

		public Runtime.Gameplay.Features.Teleportation.TeleportInitiatedEvent TeleportInitiatedEventC => GetComponent<Runtime.Gameplay.Features.Teleportation.TeleportInitiatedEvent>();

		public Runtime.Utilities.Reactive.ReactiveEvent<UnityEngine.Vector3> TeleportInitiatedEvent => TeleportInitiatedEventC.Value;

		public bool TryGetTeleportInitiatedEvent(out Runtime.Utilities.Reactive.ReactiveEvent<UnityEngine.Vector3> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Teleportation.TeleportInitiatedEvent component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveEvent<UnityEngine.Vector3>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddTeleportInitiatedEvent()
		{
			return AddComponent(new Runtime.Gameplay.Features.Teleportation.TeleportInitiatedEvent() { Value = new Runtime.Utilities.Reactive.ReactiveEvent<UnityEngine.Vector3>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddTeleportInitiatedEvent(Runtime.Utilities.Reactive.ReactiveEvent<UnityEngine.Vector3> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Teleportation.TeleportInitiatedEvent() {Value = value});
		}

		public Runtime.Gameplay.Features.Teleportation.IsTeleportAvailable IsTeleportAvailableC => GetComponent<Runtime.Gameplay.Features.Teleportation.IsTeleportAvailable>();

		public Runtime.Utilities.Conditions.ICompositeCondition IsTeleportAvailable => IsTeleportAvailableC.Value;

		public bool TryGetIsTeleportAvailable(out Runtime.Utilities.Conditions.ICompositeCondition value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Teleportation.IsTeleportAvailable component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Conditions.ICompositeCondition);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsTeleportAvailable(Runtime.Utilities.Conditions.ICompositeCondition value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Teleportation.IsTeleportAvailable() {Value = value});
		}

		public Runtime.Gameplay.Features.Teleportation.CanTeleportNow CanTeleportNowC => GetComponent<Runtime.Gameplay.Features.Teleportation.CanTeleportNow>();

		public Runtime.Utilities.Conditions.ICompositeCondition CanTeleportNow => CanTeleportNowC.Value;

		public bool TryGetCanTeleportNow(out Runtime.Utilities.Conditions.ICompositeCondition value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Teleportation.CanTeleportNow component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Conditions.ICompositeCondition);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCanTeleportNow(Runtime.Utilities.Conditions.ICompositeCondition value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Teleportation.CanTeleportNow() {Value = value});
		}

		public Runtime.Gameplay.Features.Team.EntityTeam EntityTeamC => GetComponent<Runtime.Gameplay.Features.Team.EntityTeam>();

		public Runtime.Utilities.Reactive.ReactiveVariable<Runtime.Gameplay.Features.Team.Teams> EntityTeam => EntityTeamC.Value;

		public bool TryGetEntityTeam(out Runtime.Utilities.Reactive.ReactiveVariable<Runtime.Gameplay.Features.Team.Teams> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Team.EntityTeam component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<Runtime.Gameplay.Features.Team.Teams>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddEntityTeam()
		{
			return AddComponent(new Runtime.Gameplay.Features.Team.EntityTeam() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<Runtime.Gameplay.Features.Team.Teams>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddEntityTeam(Runtime.Utilities.Reactive.ReactiveVariable<Runtime.Gameplay.Features.Team.Teams> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Team.EntityTeam() {Value = value});
		}

		public Runtime.Gameplay.Features.MovementFeature.MoveSpeed MoveSpeedC => GetComponent<Runtime.Gameplay.Features.MovementFeature.MoveSpeed>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> MoveSpeed => MoveSpeedC.Value;

		public bool TryGetMoveSpeed(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.MovementFeature.MoveSpeed component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddMoveSpeed()
		{
			return AddComponent(new Runtime.Gameplay.Features.MovementFeature.MoveSpeed() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddMoveSpeed(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.MovementFeature.MoveSpeed() {Value = value});
		}

		public Runtime.Gameplay.Features.MovementFeature.MoveDirection MoveDirectionC => GetComponent<Runtime.Gameplay.Features.MovementFeature.MoveDirection>();

		public Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Vector3> MoveDirection => MoveDirectionC.Value;

		public bool TryGetMoveDirection(out Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Vector3> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.MovementFeature.MoveDirection component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Vector3>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddMoveDirection()
		{
			return AddComponent(new Runtime.Gameplay.Features.MovementFeature.MoveDirection() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Vector3>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddMoveDirection(Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Vector3> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.MovementFeature.MoveDirection() {Value = value});
		}

		public Runtime.Gameplay.Features.MovementFeature.MovementThreshold MovementThresholdC => GetComponent<Runtime.Gameplay.Features.MovementFeature.MovementThreshold>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> MovementThreshold => MovementThresholdC.Value;

		public bool TryGetMovementThreshold(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.MovementFeature.MovementThreshold component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddMovementThreshold()
		{
			return AddComponent(new Runtime.Gameplay.Features.MovementFeature.MovementThreshold() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddMovementThreshold(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.MovementFeature.MovementThreshold() {Value = value});
		}

		public Runtime.Gameplay.Features.MovementFeature.RotationDirection RotationDirectionC => GetComponent<Runtime.Gameplay.Features.MovementFeature.RotationDirection>();

		public Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Vector3> RotationDirection => RotationDirectionC.Value;

		public bool TryGetRotationDirection(out Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Vector3> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.MovementFeature.RotationDirection component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Vector3>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddRotationDirection()
		{
			return AddComponent(new Runtime.Gameplay.Features.MovementFeature.RotationDirection() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Vector3>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddRotationDirection(Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Vector3> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.MovementFeature.RotationDirection() {Value = value});
		}

		public Runtime.Gameplay.Features.MovementFeature.RotationSpeed RotationSpeedC => GetComponent<Runtime.Gameplay.Features.MovementFeature.RotationSpeed>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> RotationSpeed => RotationSpeedC.Value;

		public bool TryGetRotationSpeed(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.MovementFeature.RotationSpeed component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddRotationSpeed()
		{
			return AddComponent(new Runtime.Gameplay.Features.MovementFeature.RotationSpeed() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddRotationSpeed(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.MovementFeature.RotationSpeed() {Value = value});
		}

		public Runtime.Gameplay.Features.MovementFeature.CanMove CanMoveC => GetComponent<Runtime.Gameplay.Features.MovementFeature.CanMove>();

		public Runtime.Utilities.Conditions.ICompositeCondition CanMove => CanMoveC.Value;

		public bool TryGetCanMove(out Runtime.Utilities.Conditions.ICompositeCondition value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.MovementFeature.CanMove component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Conditions.ICompositeCondition);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCanMove(Runtime.Utilities.Conditions.ICompositeCondition value)
		{
			return AddComponent(new Runtime.Gameplay.Features.MovementFeature.CanMove() {Value = value});
		}

		public Runtime.Gameplay.Features.MovementFeature.CanRotate CanRotateC => GetComponent<Runtime.Gameplay.Features.MovementFeature.CanRotate>();

		public Runtime.Utilities.Conditions.ICompositeCondition CanRotate => CanRotateC.Value;

		public bool TryGetCanRotate(out Runtime.Utilities.Conditions.ICompositeCondition value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.MovementFeature.CanRotate component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Conditions.ICompositeCondition);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCanRotate(Runtime.Utilities.Conditions.ICompositeCondition value)
		{
			return AddComponent(new Runtime.Gameplay.Features.MovementFeature.CanRotate() {Value = value});
		}

		public Runtime.Gameplay.Features.HealthFeature.CurrentHealth CurrentHealthC => GetComponent<Runtime.Gameplay.Features.HealthFeature.CurrentHealth>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> CurrentHealth => CurrentHealthC.Value;

		public bool TryGetCurrentHealth(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.HealthFeature.CurrentHealth component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCurrentHealth()
		{
			return AddComponent(new Runtime.Gameplay.Features.HealthFeature.CurrentHealth() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCurrentHealth(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.HealthFeature.CurrentHealth() {Value = value});
		}

		public Runtime.Gameplay.Features.HealthFeature.MaxHealth MaxHealthC => GetComponent<Runtime.Gameplay.Features.HealthFeature.MaxHealth>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> MaxHealth => MaxHealthC.Value;

		public bool TryGetMaxHealth(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.HealthFeature.MaxHealth component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddMaxHealth()
		{
			return AddComponent(new Runtime.Gameplay.Features.HealthFeature.MaxHealth() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddMaxHealth(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.HealthFeature.MaxHealth() {Value = value});
		}

		public Runtime.Gameplay.Features.HealthFeature.IsDead IsDeadC => GetComponent<Runtime.Gameplay.Features.HealthFeature.IsDead>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> IsDead => IsDeadC.Value;

		public bool TryGetIsDead(out Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.HealthFeature.IsDead component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsDead()
		{
			return AddComponent(new Runtime.Gameplay.Features.HealthFeature.IsDead() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsDead(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.HealthFeature.IsDead() {Value = value});
		}

		public Runtime.Gameplay.Features.HealthFeature.MustDie MustDieC => GetComponent<Runtime.Gameplay.Features.HealthFeature.MustDie>();

		public Runtime.Utilities.Conditions.ICompositeCondition MustDie => MustDieC.Value;

		public bool TryGetMustDie(out Runtime.Utilities.Conditions.ICompositeCondition value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.HealthFeature.MustDie component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Conditions.ICompositeCondition);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddMustDie(Runtime.Utilities.Conditions.ICompositeCondition value)
		{
			return AddComponent(new Runtime.Gameplay.Features.HealthFeature.MustDie() {Value = value});
		}

		public Runtime.Gameplay.Features.HealthFeature.MustSelfRelease MustSelfReleaseC => GetComponent<Runtime.Gameplay.Features.HealthFeature.MustSelfRelease>();

		public Runtime.Utilities.Conditions.ICompositeCondition MustSelfRelease => MustSelfReleaseC.Value;

		public bool TryGetMustSelfRelease(out Runtime.Utilities.Conditions.ICompositeCondition value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.HealthFeature.MustSelfRelease component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Conditions.ICompositeCondition);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddMustSelfRelease(Runtime.Utilities.Conditions.ICompositeCondition value)
		{
			return AddComponent(new Runtime.Gameplay.Features.HealthFeature.MustSelfRelease() {Value = value});
		}

		public Runtime.Gameplay.Features.HealthFeature.SelfReleaseInitialTime SelfReleaseInitialTimeC => GetComponent<Runtime.Gameplay.Features.HealthFeature.SelfReleaseInitialTime>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> SelfReleaseInitialTime => SelfReleaseInitialTimeC.Value;

		public bool TryGetSelfReleaseInitialTime(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.HealthFeature.SelfReleaseInitialTime component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddSelfReleaseInitialTime()
		{
			return AddComponent(new Runtime.Gameplay.Features.HealthFeature.SelfReleaseInitialTime() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddSelfReleaseInitialTime(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.HealthFeature.SelfReleaseInitialTime() {Value = value});
		}

		public Runtime.Gameplay.Features.HealthFeature.SelfReleaseCurrentTime SelfReleaseCurrentTimeC => GetComponent<Runtime.Gameplay.Features.HealthFeature.SelfReleaseCurrentTime>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> SelfReleaseCurrentTime => SelfReleaseCurrentTimeC.Value;

		public bool TryGetSelfReleaseCurrentTime(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.HealthFeature.SelfReleaseCurrentTime component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddSelfReleaseCurrentTime()
		{
			return AddComponent(new Runtime.Gameplay.Features.HealthFeature.SelfReleaseCurrentTime() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddSelfReleaseCurrentTime(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.HealthFeature.SelfReleaseCurrentTime() {Value = value});
		}

		public Runtime.Gameplay.Features.HealthFeature.IsInSelfReleaseProcess IsInSelfReleaseProcessC => GetComponent<Runtime.Gameplay.Features.HealthFeature.IsInSelfReleaseProcess>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> IsInSelfReleaseProcess => IsInSelfReleaseProcessC.Value;

		public bool TryGetIsInSelfReleaseProcess(out Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.HealthFeature.IsInSelfReleaseProcess component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsInSelfReleaseProcess()
		{
			return AddComponent(new Runtime.Gameplay.Features.HealthFeature.IsInSelfReleaseProcess() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsInSelfReleaseProcess(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.HealthFeature.IsInSelfReleaseProcess() {Value = value});
		}

		public Runtime.Gameplay.Features.Energy.CurrentEnergy CurrentEnergyC => GetComponent<Runtime.Gameplay.Features.Energy.CurrentEnergy>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Int32> CurrentEnergy => CurrentEnergyC.Value;

		public bool TryGetCurrentEnergy(out Runtime.Utilities.Reactive.ReactiveVariable<System.Int32> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Energy.CurrentEnergy component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Int32>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCurrentEnergy()
		{
			return AddComponent(new Runtime.Gameplay.Features.Energy.CurrentEnergy() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Int32>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCurrentEnergy(Runtime.Utilities.Reactive.ReactiveVariable<System.Int32> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Energy.CurrentEnergy() {Value = value});
		}

		public Runtime.Gameplay.Features.Energy.MaxEnergy MaxEnergyC => GetComponent<Runtime.Gameplay.Features.Energy.MaxEnergy>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Int32> MaxEnergy => MaxEnergyC.Value;

		public bool TryGetMaxEnergy(out Runtime.Utilities.Reactive.ReactiveVariable<System.Int32> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Energy.MaxEnergy component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Int32>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddMaxEnergy()
		{
			return AddComponent(new Runtime.Gameplay.Features.Energy.MaxEnergy() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Int32>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddMaxEnergy(Runtime.Utilities.Reactive.ReactiveVariable<System.Int32> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Energy.MaxEnergy() {Value = value});
		}

		public Runtime.Gameplay.Features.Energy.EnergyRegenerationInitialCooldown EnergyRegenerationInitialCooldownC => GetComponent<Runtime.Gameplay.Features.Energy.EnergyRegenerationInitialCooldown>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> EnergyRegenerationInitialCooldown => EnergyRegenerationInitialCooldownC.Value;

		public bool TryGetEnergyRegenerationInitialCooldown(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Energy.EnergyRegenerationInitialCooldown component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddEnergyRegenerationInitialCooldown()
		{
			return AddComponent(new Runtime.Gameplay.Features.Energy.EnergyRegenerationInitialCooldown() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddEnergyRegenerationInitialCooldown(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Energy.EnergyRegenerationInitialCooldown() {Value = value});
		}

		public Runtime.Gameplay.Features.Energy.EnergyRegenerationCurrentCooldown EnergyRegenerationCurrentCooldownC => GetComponent<Runtime.Gameplay.Features.Energy.EnergyRegenerationCurrentCooldown>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> EnergyRegenerationCurrentCooldown => EnergyRegenerationCurrentCooldownC.Value;

		public bool TryGetEnergyRegenerationCurrentCooldown(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Energy.EnergyRegenerationCurrentCooldown component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddEnergyRegenerationCurrentCooldown()
		{
			return AddComponent(new Runtime.Gameplay.Features.Energy.EnergyRegenerationCurrentCooldown() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddEnergyRegenerationCurrentCooldown(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Energy.EnergyRegenerationCurrentCooldown() {Value = value});
		}

		public Runtime.Gameplay.Features.Energy.IsEnergyRegenerationAvailable IsEnergyRegenerationAvailableC => GetComponent<Runtime.Gameplay.Features.Energy.IsEnergyRegenerationAvailable>();

		public Runtime.Utilities.Conditions.ICompositeCondition IsEnergyRegenerationAvailable => IsEnergyRegenerationAvailableC.Value;

		public bool TryGetIsEnergyRegenerationAvailable(out Runtime.Utilities.Conditions.ICompositeCondition value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Energy.IsEnergyRegenerationAvailable component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Conditions.ICompositeCondition);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsEnergyRegenerationAvailable(Runtime.Utilities.Conditions.ICompositeCondition value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Energy.IsEnergyRegenerationAvailable() {Value = value});
		}

		public Runtime.Gameplay.Features.Energy.CanRegenerateEnergyNow CanRegenerateEnergyNowC => GetComponent<Runtime.Gameplay.Features.Energy.CanRegenerateEnergyNow>();

		public Runtime.Utilities.Conditions.ICompositeCondition CanRegenerateEnergyNow => CanRegenerateEnergyNowC.Value;

		public bool TryGetCanRegenerateEnergyNow(out Runtime.Utilities.Conditions.ICompositeCondition value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Energy.CanRegenerateEnergyNow component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Conditions.ICompositeCondition);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCanRegenerateEnergyNow(Runtime.Utilities.Conditions.ICompositeCondition value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Energy.CanRegenerateEnergyNow() {Value = value});
		}

		public Runtime.Gameplay.Features.Energy.EnergyRegeneratedEvent EnergyRegeneratedEventC => GetComponent<Runtime.Gameplay.Features.Energy.EnergyRegeneratedEvent>();

		public Runtime.Utilities.Reactive.ReactiveEvent<System.Int32> EnergyRegeneratedEvent => EnergyRegeneratedEventC.Value;

		public bool TryGetEnergyRegeneratedEvent(out Runtime.Utilities.Reactive.ReactiveEvent<System.Int32> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Energy.EnergyRegeneratedEvent component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveEvent<System.Int32>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddEnergyRegeneratedEvent()
		{
			return AddComponent(new Runtime.Gameplay.Features.Energy.EnergyRegeneratedEvent() { Value = new Runtime.Utilities.Reactive.ReactiveEvent<System.Int32>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddEnergyRegeneratedEvent(Runtime.Utilities.Reactive.ReactiveEvent<System.Int32> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Energy.EnergyRegeneratedEvent() {Value = value});
		}

		public Runtime.Gameplay.Features.Energy.FlatRegenerationEnergyAmount FlatRegenerationEnergyAmountC => GetComponent<Runtime.Gameplay.Features.Energy.FlatRegenerationEnergyAmount>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Int32> FlatRegenerationEnergyAmount => FlatRegenerationEnergyAmountC.Value;

		public bool TryGetFlatRegenerationEnergyAmount(out Runtime.Utilities.Reactive.ReactiveVariable<System.Int32> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Energy.FlatRegenerationEnergyAmount component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Int32>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddFlatRegenerationEnergyAmount()
		{
			return AddComponent(new Runtime.Gameplay.Features.Energy.FlatRegenerationEnergyAmount() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Int32>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddFlatRegenerationEnergyAmount(Runtime.Utilities.Reactive.ReactiveVariable<System.Int32> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Energy.FlatRegenerationEnergyAmount() {Value = value});
		}

		public Runtime.Gameplay.Features.Energy.PercentageRegenerationEnergyAmount PercentageRegenerationEnergyAmountC => GetComponent<Runtime.Gameplay.Features.Energy.PercentageRegenerationEnergyAmount>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> PercentageRegenerationEnergyAmount => PercentageRegenerationEnergyAmountC.Value;

		public bool TryGetPercentageRegenerationEnergyAmount(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Energy.PercentageRegenerationEnergyAmount component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddPercentageRegenerationEnergyAmount()
		{
			return AddComponent(new Runtime.Gameplay.Features.Energy.PercentageRegenerationEnergyAmount() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddPercentageRegenerationEnergyAmount(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Energy.PercentageRegenerationEnergyAmount() {Value = value});
		}

		public Runtime.Gameplay.Features.Energy.EnergyCostPerTeleport EnergyCostPerTeleportC => GetComponent<Runtime.Gameplay.Features.Energy.EnergyCostPerTeleport>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Int32> EnergyCostPerTeleport => EnergyCostPerTeleportC.Value;

		public bool TryGetEnergyCostPerTeleport(out Runtime.Utilities.Reactive.ReactiveVariable<System.Int32> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Energy.EnergyCostPerTeleport component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Int32>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddEnergyCostPerTeleport()
		{
			return AddComponent(new Runtime.Gameplay.Features.Energy.EnergyCostPerTeleport() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Int32>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddEnergyCostPerTeleport(Runtime.Utilities.Reactive.ReactiveVariable<System.Int32> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Energy.EnergyCostPerTeleport() {Value = value});
		}

		public Runtime.Gameplay.Features.Contacts.BodyContactCollidersBuffer BodyContactCollidersBufferC => GetComponent<Runtime.Gameplay.Features.Contacts.BodyContactCollidersBuffer>();

		public Runtime.Utilities.Buffer<UnityEngine.Collider> BodyContactCollidersBuffer => BodyContactCollidersBufferC.Value;

		public bool TryGetBodyContactCollidersBuffer(out Runtime.Utilities.Buffer<UnityEngine.Collider> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Contacts.BodyContactCollidersBuffer component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Buffer<UnityEngine.Collider>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddBodyContactCollidersBuffer(Runtime.Utilities.Buffer<UnityEngine.Collider> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Contacts.BodyContactCollidersBuffer() {Value = value});
		}

		public Runtime.Gameplay.Features.Contacts.BodyContactEntitiesBuffer BodyContactEntitiesBufferC => GetComponent<Runtime.Gameplay.Features.Contacts.BodyContactEntitiesBuffer>();

		public Runtime.Utilities.Buffer<Runtime.Gameplay.EntitiesCore.Entity> BodyContactEntitiesBuffer => BodyContactEntitiesBufferC.Value;

		public bool TryGetBodyContactEntitiesBuffer(out Runtime.Utilities.Buffer<Runtime.Gameplay.EntitiesCore.Entity> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Contacts.BodyContactEntitiesBuffer component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Buffer<Runtime.Gameplay.EntitiesCore.Entity>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddBodyContactEntitiesBuffer(Runtime.Utilities.Buffer<Runtime.Gameplay.EntitiesCore.Entity> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Contacts.BodyContactEntitiesBuffer() {Value = value});
		}

		public Runtime.Gameplay.Features.Contacts.ContactLayerMask ContactLayerMaskC => GetComponent<Runtime.Gameplay.Features.Contacts.ContactLayerMask>();

		public UnityEngine.LayerMask ContactLayerMask => ContactLayerMaskC.Value;

		public bool TryGetContactLayerMask(out UnityEngine.LayerMask value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Contacts.ContactLayerMask component);
			 if(result)
				value = component.Value;
			else
				value = default(UnityEngine.LayerMask);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddContactLayerMask(UnityEngine.LayerMask value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Contacts.ContactLayerMask() {Value = value});
		}

		public Runtime.Gameplay.Features.Contacts.CollidersDetectionRadius CollidersDetectionRadiusC => GetComponent<Runtime.Gameplay.Features.Contacts.CollidersDetectionRadius>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> CollidersDetectionRadius => CollidersDetectionRadiusC.Value;

		public bool TryGetCollidersDetectionRadius(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Contacts.CollidersDetectionRadius component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCollidersDetectionRadius()
		{
			return AddComponent(new Runtime.Gameplay.Features.Contacts.CollidersDetectionRadius() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCollidersDetectionRadius(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Contacts.CollidersDetectionRadius() {Value = value});
		}

		public Runtime.Gameplay.Features.Contacts.CollidersDetectionPoint CollidersDetectionPointC => GetComponent<Runtime.Gameplay.Features.Contacts.CollidersDetectionPoint>();

		public Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Transform> CollidersDetectionPoint => CollidersDetectionPointC.Value;

		public bool TryGetCollidersDetectionPoint(out Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Transform> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Contacts.CollidersDetectionPoint component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Transform>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCollidersDetectionPoint()
		{
			return AddComponent(new Runtime.Gameplay.Features.Contacts.CollidersDetectionPoint() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Transform>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCollidersDetectionPoint(Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Transform> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Contacts.CollidersDetectionPoint() {Value = value});
		}

		public Runtime.Gameplay.Features.Contacts.RadiusContactCollidersBuffer RadiusContactCollidersBufferC => GetComponent<Runtime.Gameplay.Features.Contacts.RadiusContactCollidersBuffer>();

		public Runtime.Utilities.Buffer<UnityEngine.Collider> RadiusContactCollidersBuffer => RadiusContactCollidersBufferC.Value;

		public bool TryGetRadiusContactCollidersBuffer(out Runtime.Utilities.Buffer<UnityEngine.Collider> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Contacts.RadiusContactCollidersBuffer component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Buffer<UnityEngine.Collider>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddRadiusContactCollidersBuffer(Runtime.Utilities.Buffer<UnityEngine.Collider> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Contacts.RadiusContactCollidersBuffer() {Value = value});
		}

		public Runtime.Gameplay.Features.Contacts.RadiusContactEntitiesBuffer RadiusContactEntitiesBufferC => GetComponent<Runtime.Gameplay.Features.Contacts.RadiusContactEntitiesBuffer>();

		public Runtime.Utilities.Buffer<Runtime.Gameplay.EntitiesCore.Entity> RadiusContactEntitiesBuffer => RadiusContactEntitiesBufferC.Value;

		public bool TryGetRadiusContactEntitiesBuffer(out Runtime.Utilities.Buffer<Runtime.Gameplay.EntitiesCore.Entity> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Contacts.RadiusContactEntitiesBuffer component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Buffer<Runtime.Gameplay.EntitiesCore.Entity>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddRadiusContactEntitiesBuffer(Runtime.Utilities.Buffer<Runtime.Gameplay.EntitiesCore.Entity> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Contacts.RadiusContactEntitiesBuffer() {Value = value});
		}

		public Runtime.Gameplay.Features.ApplyDamage.ApplyDamageRequest ApplyDamageRequestC => GetComponent<Runtime.Gameplay.Features.ApplyDamage.ApplyDamageRequest>();

		public Runtime.Utilities.Reactive.ReactiveEvent<System.Single> ApplyDamageRequest => ApplyDamageRequestC.Value;

		public bool TryGetApplyDamageRequest(out Runtime.Utilities.Reactive.ReactiveEvent<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.ApplyDamage.ApplyDamageRequest component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveEvent<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddApplyDamageRequest()
		{
			return AddComponent(new Runtime.Gameplay.Features.ApplyDamage.ApplyDamageRequest() { Value = new Runtime.Utilities.Reactive.ReactiveEvent<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddApplyDamageRequest(Runtime.Utilities.Reactive.ReactiveEvent<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.ApplyDamage.ApplyDamageRequest() {Value = value});
		}

		public Runtime.Gameplay.Features.RadiusTakeDamage.DealAoEDamageRequest DealAoEDamageRequestC => GetComponent<Runtime.Gameplay.Features.RadiusTakeDamage.DealAoEDamageRequest>();

		public Runtime.Utilities.Reactive.ReactiveEvent<System.Single> DealAoEDamageRequest => DealAoEDamageRequestC.Value;

		public bool TryGetDealAoEDamageRequest(out Runtime.Utilities.Reactive.ReactiveEvent<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.RadiusTakeDamage.DealAoEDamageRequest component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveEvent<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddDealAoEDamageRequest()
		{
			return AddComponent(new Runtime.Gameplay.Features.RadiusTakeDamage.DealAoEDamageRequest() { Value = new Runtime.Utilities.Reactive.ReactiveEvent<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddDealAoEDamageRequest(Runtime.Utilities.Reactive.ReactiveEvent<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.RadiusTakeDamage.DealAoEDamageRequest() {Value = value});
		}

		public Runtime.Gameplay.Features.RadiusTakeDamage.AoEDamageMultiplier AoEDamageMultiplierC => GetComponent<Runtime.Gameplay.Features.RadiusTakeDamage.AoEDamageMultiplier>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> AoEDamageMultiplier => AoEDamageMultiplierC.Value;

		public bool TryGetAoEDamageMultiplier(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.RadiusTakeDamage.AoEDamageMultiplier component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddAoEDamageMultiplier()
		{
			return AddComponent(new Runtime.Gameplay.Features.RadiusTakeDamage.AoEDamageMultiplier() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddAoEDamageMultiplier(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.RadiusTakeDamage.AoEDamageMultiplier() {Value = value});
		}

		public Runtime.Gameplay.Common.RigidbodyComponent RigidbodyC => GetComponent<Runtime.Gameplay.Common.RigidbodyComponent>();

		public UnityEngine.Rigidbody Rigidbody => RigidbodyC.Value;

		public bool TryGetRigidbody(out UnityEngine.Rigidbody value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Common.RigidbodyComponent component);
			 if(result)
				value = component.Value;
			else
				value = default(UnityEngine.Rigidbody);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddRigidbody(UnityEngine.Rigidbody value)
		{
			return AddComponent(new Runtime.Gameplay.Common.RigidbodyComponent() {Value = value});
		}

		public Runtime.Gameplay.Common.CharacterControllerComponent CharacterControllerC => GetComponent<Runtime.Gameplay.Common.CharacterControllerComponent>();

		public UnityEngine.CharacterController CharacterController => CharacterControllerC.Value;

		public bool TryGetCharacterController(out UnityEngine.CharacterController value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Common.CharacterControllerComponent component);
			 if(result)
				value = component.Value;
			else
				value = default(UnityEngine.CharacterController);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCharacterController(UnityEngine.CharacterController value)
		{
			return AddComponent(new Runtime.Gameplay.Common.CharacterControllerComponent() {Value = value});
		}

		public Runtime.Gameplay.Common.TransformComponent TransformC => GetComponent<Runtime.Gameplay.Common.TransformComponent>();

		public UnityEngine.Transform Transform => TransformC.Value;

		public bool TryGetTransform(out UnityEngine.Transform value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Common.TransformComponent component);
			 if(result)
				value = component.Value;
			else
				value = default(UnityEngine.Transform);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddTransform(UnityEngine.Transform value)
		{
			return AddComponent(new Runtime.Gameplay.Common.TransformComponent() {Value = value});
		}

		public Runtime.Gameplay.Common.BodyCollider BodyColliderC => GetComponent<Runtime.Gameplay.Common.BodyCollider>();

		public UnityEngine.CapsuleCollider BodyCollider => BodyColliderC.Value;

		public bool TryGetBodyCollider(out UnityEngine.CapsuleCollider value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Common.BodyCollider component);
			 if(result)
				value = component.Value;
			else
				value = default(UnityEngine.CapsuleCollider);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddBodyCollider(UnityEngine.CapsuleCollider value)
		{
			return AddComponent(new Runtime.Gameplay.Common.BodyCollider() {Value = value});
		}

	}
}
