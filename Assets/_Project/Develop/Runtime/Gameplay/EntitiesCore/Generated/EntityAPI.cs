namespace Runtime.Gameplay.EntitiesCore
{
	public partial class Entity
	{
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

		public Runtime.Gameplay.Common.RigidbodyComponent RigidbodyC => GetComponent<Runtime.Gameplay.Common.RigidbodyComponent>();

		public UnityEngine.Rigidbody Rigidbody => RigidbodyC.Value;

		public Runtime.Gameplay.EntitiesCore.Entity AddRigidbody(UnityEngine.Rigidbody value)
		{
			return AddComponent(new Runtime.Gameplay.Common.RigidbodyComponent() {Value = value});
		}

	}
}
