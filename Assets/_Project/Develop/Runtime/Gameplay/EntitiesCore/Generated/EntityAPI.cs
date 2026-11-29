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

		public Runtime.Gameplay.Features.Teleportation.RandomTeleportRequest RandomTeleportRequestC => GetComponent<Runtime.Gameplay.Features.Teleportation.RandomTeleportRequest>();

		public Runtime.Utilities.Reactive.ReactiveEvent RandomTeleportRequest => RandomTeleportRequestC.Value;

		public bool TryGetRandomTeleportRequest(out Runtime.Utilities.Reactive.ReactiveEvent value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Teleportation.RandomTeleportRequest component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveEvent);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddRandomTeleportRequest()
		{
			return AddComponent(new Runtime.Gameplay.Features.Teleportation.RandomTeleportRequest() { Value = new Runtime.Utilities.Reactive.ReactiveEvent() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddRandomTeleportRequest(Runtime.Utilities.Reactive.ReactiveEvent value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Teleportation.RandomTeleportRequest() {Value = value});
		}

		public Runtime.Gameplay.Features.Teleportation.TargetedTeleportRequest TargetedTeleportRequestC => GetComponent<Runtime.Gameplay.Features.Teleportation.TargetedTeleportRequest>();

		public Runtime.Utilities.Reactive.ReactiveEvent TargetedTeleportRequest => TargetedTeleportRequestC.Value;

		public bool TryGetTargetedTeleportRequest(out Runtime.Utilities.Reactive.ReactiveEvent value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Teleportation.TargetedTeleportRequest component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveEvent);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddTargetedTeleportRequest()
		{
			return AddComponent(new Runtime.Gameplay.Features.Teleportation.TargetedTeleportRequest() { Value = new Runtime.Utilities.Reactive.ReactiveEvent() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddTargetedTeleportRequest(Runtime.Utilities.Reactive.ReactiveEvent value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Teleportation.TargetedTeleportRequest() {Value = value});
		}

		public Runtime.Gameplay.Features.Teleportation.TargetedTeleportSpreadAngle TargetedTeleportSpreadAngleC => GetComponent<Runtime.Gameplay.Features.Teleportation.TargetedTeleportSpreadAngle>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> TargetedTeleportSpreadAngle => TargetedTeleportSpreadAngleC.Value;

		public bool TryGetTargetedTeleportSpreadAngle(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Teleportation.TargetedTeleportSpreadAngle component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddTargetedTeleportSpreadAngle()
		{
			return AddComponent(new Runtime.Gameplay.Features.Teleportation.TargetedTeleportSpreadAngle() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddTargetedTeleportSpreadAngle(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Teleportation.TargetedTeleportSpreadAngle() {Value = value});
		}

		public Runtime.Gameplay.Features.Teleportation.TeleportMinDistanceToTarget TeleportMinDistanceToTargetC => GetComponent<Runtime.Gameplay.Features.Teleportation.TeleportMinDistanceToTarget>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> TeleportMinDistanceToTarget => TeleportMinDistanceToTargetC.Value;

		public bool TryGetTeleportMinDistanceToTarget(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Teleportation.TeleportMinDistanceToTarget component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddTeleportMinDistanceToTarget()
		{
			return AddComponent(new Runtime.Gameplay.Features.Teleportation.TeleportMinDistanceToTarget() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddTeleportMinDistanceToTarget(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Teleportation.TeleportMinDistanceToTarget() {Value = value});
		}

		public Runtime.Gameplay.Features.Teleportation.TeleportAroundTargetMaxDistance TeleportAroundTargetMaxDistanceC => GetComponent<Runtime.Gameplay.Features.Teleportation.TeleportAroundTargetMaxDistance>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> TeleportAroundTargetMaxDistance => TeleportAroundTargetMaxDistanceC.Value;

		public bool TryGetTeleportAroundTargetMaxDistance(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Teleportation.TeleportAroundTargetMaxDistance component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddTeleportAroundTargetMaxDistance()
		{
			return AddComponent(new Runtime.Gameplay.Features.Teleportation.TeleportAroundTargetMaxDistance() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddTeleportAroundTargetMaxDistance(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Teleportation.TeleportAroundTargetMaxDistance() {Value = value});
		}

		public Runtime.Gameplay.Features.Teleportation.AroundTargetTeleportRequest AroundTargetTeleportRequestC => GetComponent<Runtime.Gameplay.Features.Teleportation.AroundTargetTeleportRequest>();

		public Runtime.Utilities.Reactive.ReactiveEvent AroundTargetTeleportRequest => AroundTargetTeleportRequestC.Value;

		public bool TryGetAroundTargetTeleportRequest(out Runtime.Utilities.Reactive.ReactiveEvent value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Teleportation.AroundTargetTeleportRequest component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveEvent);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddAroundTargetTeleportRequest()
		{
			return AddComponent(new Runtime.Gameplay.Features.Teleportation.AroundTargetTeleportRequest() { Value = new Runtime.Utilities.Reactive.ReactiveEvent() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddAroundTargetTeleportRequest(Runtime.Utilities.Reactive.ReactiveEvent value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Teleportation.AroundTargetTeleportRequest() {Value = value});
		}

		public Runtime.Gameplay.Features.Teleportation.AroundTargetTeleportMinSwitchDistance AroundTargetTeleportMinSwitchDistanceC => GetComponent<Runtime.Gameplay.Features.Teleportation.AroundTargetTeleportMinSwitchDistance>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> AroundTargetTeleportMinSwitchDistance => AroundTargetTeleportMinSwitchDistanceC.Value;

		public bool TryGetAroundTargetTeleportMinSwitchDistance(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Teleportation.AroundTargetTeleportMinSwitchDistance component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddAroundTargetTeleportMinSwitchDistance()
		{
			return AddComponent(new Runtime.Gameplay.Features.Teleportation.AroundTargetTeleportMinSwitchDistance() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddAroundTargetTeleportMinSwitchDistance(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Teleportation.AroundTargetTeleportMinSwitchDistance() {Value = value});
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

		public Runtime.Gameplay.Features.TargetSelection.TargetSelectionRadius TargetSelectionRadiusC => GetComponent<Runtime.Gameplay.Features.TargetSelection.TargetSelectionRadius>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> TargetSelectionRadius => TargetSelectionRadiusC.Value;

		public bool TryGetTargetSelectionRadius(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.TargetSelection.TargetSelectionRadius component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddTargetSelectionRadius()
		{
			return AddComponent(new Runtime.Gameplay.Features.TargetSelection.TargetSelectionRadius() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddTargetSelectionRadius(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.TargetSelection.TargetSelectionRadius() {Value = value});
		}

		public Runtime.Gameplay.Features.TargetSelection.CurrentTarget CurrentTargetC => GetComponent<Runtime.Gameplay.Features.TargetSelection.CurrentTarget>();

		public Runtime.Utilities.Reactive.ReactiveVariable<Runtime.Gameplay.EntitiesCore.Entity> CurrentTarget => CurrentTargetC.Value;

		public bool TryGetCurrentTarget(out Runtime.Utilities.Reactive.ReactiveVariable<Runtime.Gameplay.EntitiesCore.Entity> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.TargetSelection.CurrentTarget component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<Runtime.Gameplay.EntitiesCore.Entity>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCurrentTarget()
		{
			return AddComponent(new Runtime.Gameplay.Features.TargetSelection.CurrentTarget() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<Runtime.Gameplay.EntitiesCore.Entity>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCurrentTarget(Runtime.Utilities.Reactive.ReactiveVariable<Runtime.Gameplay.EntitiesCore.Entity> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.TargetSelection.CurrentTarget() {Value = value});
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

		public Runtime.Gameplay.Features.MovementFeature.IsMoving IsMovingC => GetComponent<Runtime.Gameplay.Features.MovementFeature.IsMoving>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> IsMoving => IsMovingC.Value;

		public bool TryGetIsMoving(out Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.MovementFeature.IsMoving component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsMoving()
		{
			return AddComponent(new Runtime.Gameplay.Features.MovementFeature.IsMoving() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsMoving(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.MovementFeature.IsMoving() {Value = value});
		}

		public Runtime.Gameplay.Features.MovementFeature.IsRotating IsRotatingC => GetComponent<Runtime.Gameplay.Features.MovementFeature.IsRotating>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> IsRotating => IsRotatingC.Value;

		public bool TryGetIsRotating(out Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.MovementFeature.IsRotating component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsRotating()
		{
			return AddComponent(new Runtime.Gameplay.Features.MovementFeature.IsRotating() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsRotating(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.MovementFeature.IsRotating() {Value = value});
		}

		public Runtime.Gameplay.Features.MovementFeature.IsMovementInputAllowed IsMovementInputAllowedC => GetComponent<Runtime.Gameplay.Features.MovementFeature.IsMovementInputAllowed>();

		public Runtime.Utilities.Conditions.ICompositeCondition IsMovementInputAllowed => IsMovementInputAllowedC.Value;

		public bool TryGetIsMovementInputAllowed(out Runtime.Utilities.Conditions.ICompositeCondition value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.MovementFeature.IsMovementInputAllowed component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Conditions.ICompositeCondition);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsMovementInputAllowed(Runtime.Utilities.Conditions.ICompositeCondition value)
		{
			return AddComponent(new Runtime.Gameplay.Features.MovementFeature.IsMovementInputAllowed() {Value = value});
		}

		public Runtime.Gameplay.Features.MovementFeature.IsRotationInputAllowed IsRotationInputAllowedC => GetComponent<Runtime.Gameplay.Features.MovementFeature.IsRotationInputAllowed>();

		public Runtime.Utilities.Conditions.ICompositeCondition IsRotationInputAllowed => IsRotationInputAllowedC.Value;

		public bool TryGetIsRotationInputAllowed(out Runtime.Utilities.Conditions.ICompositeCondition value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.MovementFeature.IsRotationInputAllowed component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Conditions.ICompositeCondition);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsRotationInputAllowed(Runtime.Utilities.Conditions.ICompositeCondition value)
		{
			return AddComponent(new Runtime.Gameplay.Features.MovementFeature.IsRotationInputAllowed() {Value = value});
		}

		public Runtime.Gameplay.Features.MovementFeature.RotationSensitivity RotationSensitivityC => GetComponent<Runtime.Gameplay.Features.MovementFeature.RotationSensitivity>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> RotationSensitivity => RotationSensitivityC.Value;

		public bool TryGetRotationSensitivity(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.MovementFeature.RotationSensitivity component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddRotationSensitivity()
		{
			return AddComponent(new Runtime.Gameplay.Features.MovementFeature.RotationSensitivity() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddRotationSensitivity(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.MovementFeature.RotationSensitivity() {Value = value});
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

		public Runtime.Gameplay.Features.Energy.ReservedEnergyPercentage ReservedEnergyPercentageC => GetComponent<Runtime.Gameplay.Features.Energy.ReservedEnergyPercentage>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> ReservedEnergyPercentage => ReservedEnergyPercentageC.Value;

		public bool TryGetReservedEnergyPercentage(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Energy.ReservedEnergyPercentage component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddReservedEnergyPercentage()
		{
			return AddComponent(new Runtime.Gameplay.Features.Energy.ReservedEnergyPercentage() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddReservedEnergyPercentage(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Energy.ReservedEnergyPercentage() {Value = value});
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

		public Runtime.Gameplay.Features.Contacts.DeathMaskLayer DeathMaskLayerC => GetComponent<Runtime.Gameplay.Features.Contacts.DeathMaskLayer>();

		public UnityEngine.LayerMask DeathMaskLayer => DeathMaskLayerC.Value;

		public bool TryGetDeathMaskLayer(out UnityEngine.LayerMask value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Contacts.DeathMaskLayer component);
			 if(result)
				value = component.Value;
			else
				value = default(UnityEngine.LayerMask);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddDeathMaskLayer(UnityEngine.LayerMask value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Contacts.DeathMaskLayer() {Value = value});
		}

		public Runtime.Gameplay.Features.Contacts.IsTouchingDeathMask IsTouchingDeathMaskC => GetComponent<Runtime.Gameplay.Features.Contacts.IsTouchingDeathMask>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> IsTouchingDeathMask => IsTouchingDeathMaskC.Value;

		public bool TryGetIsTouchingDeathMask(out Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Contacts.IsTouchingDeathMask component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsTouchingDeathMask()
		{
			return AddComponent(new Runtime.Gameplay.Features.Contacts.IsTouchingDeathMask() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsTouchingDeathMask(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Contacts.IsTouchingDeathMask() {Value = value});
		}

		public Runtime.Gameplay.Features.Contacts.IsTouchingOtherTeam IsTouchingOtherTeamC => GetComponent<Runtime.Gameplay.Features.Contacts.IsTouchingOtherTeam>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> IsTouchingOtherTeam => IsTouchingOtherTeamC.Value;

		public bool TryGetIsTouchingOtherTeam(out Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Contacts.IsTouchingOtherTeam component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsTouchingOtherTeam()
		{
			return AddComponent(new Runtime.Gameplay.Features.Contacts.IsTouchingOtherTeam() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsTouchingOtherTeam(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Contacts.IsTouchingOtherTeam() {Value = value});
		}

		public Runtime.Gameplay.Features.ContactDamage.BodyContactDamage BodyContactDamageC => GetComponent<Runtime.Gameplay.Features.ContactDamage.BodyContactDamage>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> BodyContactDamage => BodyContactDamageC.Value;

		public bool TryGetBodyContactDamage(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.ContactDamage.BodyContactDamage component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddBodyContactDamage()
		{
			return AddComponent(new Runtime.Gameplay.Features.ContactDamage.BodyContactDamage() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddBodyContactDamage(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.ContactDamage.BodyContactDamage() {Value = value});
		}

		public Runtime.Gameplay.Features.Attack.StartAttackRequest StartAttackRequestC => GetComponent<Runtime.Gameplay.Features.Attack.StartAttackRequest>();

		public Runtime.Utilities.Reactive.ReactiveEvent StartAttackRequest => StartAttackRequestC.Value;

		public bool TryGetStartAttackRequest(out Runtime.Utilities.Reactive.ReactiveEvent value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Attack.StartAttackRequest component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveEvent);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddStartAttackRequest()
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.StartAttackRequest() { Value = new Runtime.Utilities.Reactive.ReactiveEvent() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddStartAttackRequest(Runtime.Utilities.Reactive.ReactiveEvent value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.StartAttackRequest() {Value = value});
		}

		public Runtime.Gameplay.Features.Attack.StartAttackEvent StartAttackEventC => GetComponent<Runtime.Gameplay.Features.Attack.StartAttackEvent>();

		public Runtime.Utilities.Reactive.ReactiveEvent StartAttackEvent => StartAttackEventC.Value;

		public bool TryGetStartAttackEvent(out Runtime.Utilities.Reactive.ReactiveEvent value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Attack.StartAttackEvent component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveEvent);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddStartAttackEvent()
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.StartAttackEvent() { Value = new Runtime.Utilities.Reactive.ReactiveEvent() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddStartAttackEvent(Runtime.Utilities.Reactive.ReactiveEvent value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.StartAttackEvent() {Value = value});
		}

		public Runtime.Gameplay.Features.Attack.EndAttackEvent EndAttackEventC => GetComponent<Runtime.Gameplay.Features.Attack.EndAttackEvent>();

		public Runtime.Utilities.Reactive.ReactiveEvent EndAttackEvent => EndAttackEventC.Value;

		public bool TryGetEndAttackEvent(out Runtime.Utilities.Reactive.ReactiveEvent value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Attack.EndAttackEvent component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveEvent);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddEndAttackEvent()
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.EndAttackEvent() { Value = new Runtime.Utilities.Reactive.ReactiveEvent() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddEndAttackEvent(Runtime.Utilities.Reactive.ReactiveEvent value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.EndAttackEvent() {Value = value});
		}

		public Runtime.Gameplay.Features.Attack.AttackProcessInitialTime AttackProcessInitialTimeC => GetComponent<Runtime.Gameplay.Features.Attack.AttackProcessInitialTime>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> AttackProcessInitialTime => AttackProcessInitialTimeC.Value;

		public bool TryGetAttackProcessInitialTime(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Attack.AttackProcessInitialTime component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddAttackProcessInitialTime()
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.AttackProcessInitialTime() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddAttackProcessInitialTime(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.AttackProcessInitialTime() {Value = value});
		}

		public Runtime.Gameplay.Features.Attack.AttackProcessCurrentTime AttackProcessCurrentTimeC => GetComponent<Runtime.Gameplay.Features.Attack.AttackProcessCurrentTime>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> AttackProcessCurrentTime => AttackProcessCurrentTimeC.Value;

		public bool TryGetAttackProcessCurrentTime(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Attack.AttackProcessCurrentTime component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddAttackProcessCurrentTime()
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.AttackProcessCurrentTime() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddAttackProcessCurrentTime(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.AttackProcessCurrentTime() {Value = value});
		}

		public Runtime.Gameplay.Features.Attack.InAttackProcess InAttackProcessC => GetComponent<Runtime.Gameplay.Features.Attack.InAttackProcess>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> InAttackProcess => InAttackProcessC.Value;

		public bool TryGetInAttackProcess(out Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Attack.InAttackProcess component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddInAttackProcess()
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.InAttackProcess() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddInAttackProcess(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.InAttackProcess() {Value = value});
		}

		public Runtime.Gameplay.Features.Attack.CanStartAttack CanStartAttackC => GetComponent<Runtime.Gameplay.Features.Attack.CanStartAttack>();

		public Runtime.Utilities.Conditions.ICompositeCondition CanStartAttack => CanStartAttackC.Value;

		public bool TryGetCanStartAttack(out Runtime.Utilities.Conditions.ICompositeCondition value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Attack.CanStartAttack component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Conditions.ICompositeCondition);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCanStartAttack(Runtime.Utilities.Conditions.ICompositeCondition value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.CanStartAttack() {Value = value});
		}

		public Runtime.Gameplay.Features.Attack.AttackDelayTime AttackDelayTimeC => GetComponent<Runtime.Gameplay.Features.Attack.AttackDelayTime>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> AttackDelayTime => AttackDelayTimeC.Value;

		public bool TryGetAttackDelayTime(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Attack.AttackDelayTime component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddAttackDelayTime()
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.AttackDelayTime() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddAttackDelayTime(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.AttackDelayTime() {Value = value});
		}

		public Runtime.Gameplay.Features.Attack.AttackDelayEndEvent AttackDelayEndEventC => GetComponent<Runtime.Gameplay.Features.Attack.AttackDelayEndEvent>();

		public Runtime.Utilities.Reactive.ReactiveEvent AttackDelayEndEvent => AttackDelayEndEventC.Value;

		public bool TryGetAttackDelayEndEvent(out Runtime.Utilities.Reactive.ReactiveEvent value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Attack.AttackDelayEndEvent component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveEvent);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddAttackDelayEndEvent()
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.AttackDelayEndEvent() { Value = new Runtime.Utilities.Reactive.ReactiveEvent() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddAttackDelayEndEvent(Runtime.Utilities.Reactive.ReactiveEvent value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.AttackDelayEndEvent() {Value = value});
		}

		public Runtime.Gameplay.Features.Attack.InstantAttackDamage InstantAttackDamageC => GetComponent<Runtime.Gameplay.Features.Attack.InstantAttackDamage>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> InstantAttackDamage => InstantAttackDamageC.Value;

		public bool TryGetInstantAttackDamage(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Attack.InstantAttackDamage component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddInstantAttackDamage()
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.InstantAttackDamage() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddInstantAttackDamage(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.InstantAttackDamage() {Value = value});
		}

		public Runtime.Gameplay.Features.Attack.ShootPoint ShootPointC => GetComponent<Runtime.Gameplay.Features.Attack.ShootPoint>();

		public UnityEngine.Transform ShootPoint => ShootPointC.Value;

		public bool TryGetShootPoint(out UnityEngine.Transform value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Attack.ShootPoint component);
			 if(result)
				value = component.Value;
			else
				value = default(UnityEngine.Transform);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddShootPoint(UnityEngine.Transform value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.ShootPoint() {Value = value});
		}

		public Runtime.Gameplay.Features.Attack.MustCancelAttack MustCancelAttackC => GetComponent<Runtime.Gameplay.Features.Attack.MustCancelAttack>();

		public Runtime.Utilities.Conditions.ICompositeCondition MustCancelAttack => MustCancelAttackC.Value;

		public bool TryGetMustCancelAttack(out Runtime.Utilities.Conditions.ICompositeCondition value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Attack.MustCancelAttack component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Conditions.ICompositeCondition);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddMustCancelAttack(Runtime.Utilities.Conditions.ICompositeCondition value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.MustCancelAttack() {Value = value});
		}

		public Runtime.Gameplay.Features.Attack.AttackCancelledEvent AttackCancelledEventC => GetComponent<Runtime.Gameplay.Features.Attack.AttackCancelledEvent>();

		public Runtime.Utilities.Reactive.ReactiveEvent AttackCancelledEvent => AttackCancelledEventC.Value;

		public bool TryGetAttackCancelledEvent(out Runtime.Utilities.Reactive.ReactiveEvent value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Attack.AttackCancelledEvent component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveEvent);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddAttackCancelledEvent()
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.AttackCancelledEvent() { Value = new Runtime.Utilities.Reactive.ReactiveEvent() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddAttackCancelledEvent(Runtime.Utilities.Reactive.ReactiveEvent value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.AttackCancelledEvent() {Value = value});
		}

		public Runtime.Gameplay.Features.Attack.AttackCooldownInitialTime AttackCooldownInitialTimeC => GetComponent<Runtime.Gameplay.Features.Attack.AttackCooldownInitialTime>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> AttackCooldownInitialTime => AttackCooldownInitialTimeC.Value;

		public bool TryGetAttackCooldownInitialTime(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Attack.AttackCooldownInitialTime component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddAttackCooldownInitialTime()
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.AttackCooldownInitialTime() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddAttackCooldownInitialTime(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.AttackCooldownInitialTime() {Value = value});
		}

		public Runtime.Gameplay.Features.Attack.AttackCooldownCurrentTime AttackCooldownCurrentTimeC => GetComponent<Runtime.Gameplay.Features.Attack.AttackCooldownCurrentTime>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> AttackCooldownCurrentTime => AttackCooldownCurrentTimeC.Value;

		public bool TryGetAttackCooldownCurrentTime(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Attack.AttackCooldownCurrentTime component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddAttackCooldownCurrentTime()
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.AttackCooldownCurrentTime() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddAttackCooldownCurrentTime(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.AttackCooldownCurrentTime() {Value = value});
		}

		public Runtime.Gameplay.Features.Attack.InAttackCooldown InAttackCooldownC => GetComponent<Runtime.Gameplay.Features.Attack.InAttackCooldown>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> InAttackCooldown => InAttackCooldownC.Value;

		public bool TryGetInAttackCooldown(out Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Attack.InAttackCooldown component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddInAttackCooldown()
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.InAttackCooldown() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddInAttackCooldown(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.Attack.InAttackCooldown() {Value = value});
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
