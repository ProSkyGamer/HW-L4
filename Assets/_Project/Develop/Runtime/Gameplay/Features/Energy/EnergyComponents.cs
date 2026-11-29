#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Conditions;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.Energy
{
    public class CurrentEnergy : IEntityComponent
    {
        public ReactiveVariable<int> Value;
    }

    public class MaxEnergy : IEntityComponent
    {
        public ReactiveVariable<int> Value;
    }

    public class EnergyRegenerationInitialCooldown : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class EnergyRegenerationCurrentCooldown : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class IsEnergyRegenerationAvailable : IEntityComponent
    {
        public ICompositeCondition Value;
    }

    public class CanRegenerateEnergyNow : IEntityComponent
    {
        public ICompositeCondition Value;
    }

    public class EnergyRegeneratedEvent : IEntityComponent
    {
        public ReactiveEvent<int> Value;
    }

    public class FlatRegenerationEnergyAmount : IEntityComponent
    {
        public ReactiveVariable<int> Value;
    }

    public class PercentageRegenerationEnergyAmount : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class EnergyCostPerTeleport : IEntityComponent
    {
        public ReactiveVariable<int> Value;
    }

    public class ReservedEnergyPercentage : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }
}