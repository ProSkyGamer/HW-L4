namespace Runtime.Gameplay.EntitiesCore
{
	public partial class Entity
	{
		public Runtime.Gameplay.Features.MovementFeature.MoveSpeed MoveSpeedC => GetComponent<Runtime.Gameplay.Features.MovementFeature.MoveSpeed>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> MoveSpeed => MoveSpeedC.Value;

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

		public Runtime.Gameplay.EntitiesCore.Entity AddRotationSpeed()
		{
			return AddComponent(new Runtime.Gameplay.Features.MovementFeature.RotationSpeed() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddRotationSpeed(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent(new Runtime.Gameplay.Features.MovementFeature.RotationSpeed() {Value = value});
		}

		public Runtime.Gameplay.Common.RigidbodyComponent RigidbodyC => GetComponent<Runtime.Gameplay.Common.RigidbodyComponent>();

		public UnityEngine.Rigidbody Rigidbody => RigidbodyC.Value;

		public Runtime.Gameplay.EntitiesCore.Entity AddRigidbody(UnityEngine.Rigidbody value)
		{
			return AddComponent(new Runtime.Gameplay.Common.RigidbodyComponent() {Value = value});
		}

		public Runtime.Gameplay.Common.CharacterControllerComponent CharacterControllerC => GetComponent<Runtime.Gameplay.Common.CharacterControllerComponent>();

		public UnityEngine.CharacterController CharacterController => CharacterControllerC.Value;

		public Runtime.Gameplay.EntitiesCore.Entity AddCharacterController(UnityEngine.CharacterController value)
		{
			return AddComponent(new Runtime.Gameplay.Common.CharacterControllerComponent() {Value = value});
		}

		public Runtime.Gameplay.Common.TransformComponent TransformC => GetComponent<Runtime.Gameplay.Common.TransformComponent>();

		public UnityEngine.Transform Transform => TransformC.Value;

		public Runtime.Gameplay.EntitiesCore.Entity AddTransform(UnityEngine.Transform value)
		{
			return AddComponent(new Runtime.Gameplay.Common.TransformComponent() {Value = value});
		}

	}
}
