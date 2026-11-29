#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Features.AI.States;
using Runtime.Gameplay.Features.TargetSelection;
using Runtime.Infrastructure.DI;
using Runtime.Utilities.Conditions;

#endregion

namespace Runtime.Gameplay.Features.AI
{
    public class BrainsFactory
    {
        private readonly DIContainer _container;
        private readonly EntitiesLiveContext _entitiesLiveContext;
        private readonly AIBrainsContext _brainsContext;

        public BrainsFactory(DIContainer container)
        {
            _container = container;
            _entitiesLiveContext = _container.Resolve<EntitiesLiveContext>();
            _brainsContext = _container.Resolve<AIBrainsContext>();
        }

        public StateMachineBrain CreateGhostBrainFor(Entity entity)
        {
            AIStateMachine teleportStateMachine = CreateTeleportStateMachine(entity);

            StateMachineBrain ghostBrain = new(teleportStateMachine);

            _brainsContext.SetFor(entity, ghostBrain);

            return ghostBrain;
        }

        private AIStateMachine CreateTeleportStateMachine(Entity entity)
        {
            IdleState idleState = new();
            RandomTeleportState randomTeleportationState = new(entity);

            TargetedTeleportTriggerState targetedTeleportTriggerState = new(entity);
            AroundTargetTeleportTriggerState aroundTargetTeleportTriggerState = new(entity);

            AIStateMachine targetedTeleportStateMachine = new();
            targetedTeleportStateMachine.AddState(targetedTeleportTriggerState);
            targetedTeleportStateMachine.AddState(aroundTargetTeleportTriggerState);

            ICompositeCondition aroundTeleportToTargetedTeleportCondition = new CompositeCondition()
                .Add(new FuncCondition(() =>
                    (entity.CurrentTarget.Value.Transform.position - entity.Transform.position).magnitude >
                    entity.AroundTargetTeleportMinSwitchDistance.Value));

            ICompositeCondition targetedTeleportToAroundTeleportCondition = new CompositeCondition()
                .Add(new FuncCondition(() => (entity.CurrentTarget.Value.Transform.position - entity.Transform.position).magnitude <=
                                             entity.AroundTargetTeleportMinSwitchDistance.Value));

            targetedTeleportStateMachine.AddTransition(targetedTeleportTriggerState, aroundTargetTeleportTriggerState,
                targetedTeleportToAroundTeleportCondition);

            targetedTeleportStateMachine.AddTransition(aroundTargetTeleportTriggerState, targetedTeleportTriggerState,
                aroundTeleportToTargetedTeleportCondition);

            AIStateMachine aiStateMachine = new();
            aiStateMachine.AddState(idleState);
            aiStateMachine.AddState(randomTeleportationState);
            aiStateMachine.AddState(targetedTeleportStateMachine);

            ICompositeCondition targetedTeleportToIdleCondition = new CompositeCondition(LogicOperation.Or)
                .Add(new FuncCondition(() => (float)entity.CurrentEnergy.Value / entity.MaxEnergy.Value < entity.ReservedEnergyPercentage.Value))
                .Add(new FuncCondition(() => entity.CurrentTarget.Value == null));

            ICompositeCondition idleToTargetedTeleportCondition = new CompositeCondition()
                .Add(new FuncCondition(() => (float)entity.CurrentEnergy.Value / entity.MaxEnergy.Value >= entity.ReservedEnergyPercentage.Value))
                .Add(new FuncCondition(() => entity.CurrentTarget.Value != null));

            ICompositeCondition randomTeleportToIdleCondition = new CompositeCondition(LogicOperation.Or)
                .Add(new FuncCondition(() => entity.CurrentEnergy.Value <= entity.EnergyCostPerTeleport.Value))
                .Add(new FuncCondition(() => entity.CurrentTarget.Value != null));

            ICompositeCondition idleToRandomTeleportCondition = new CompositeCondition()
                .Add(new FuncCondition(() => entity.CurrentEnergy.Value >= entity.EnergyCostPerTeleport.Value))
                .Add(new FuncCondition(() => entity.CurrentTarget.Value == null));

            aiStateMachine.AddTransition(targetedTeleportStateMachine, idleState, targetedTeleportToIdleCondition);
            aiStateMachine.AddTransition(idleState, targetedTeleportStateMachine, idleToTargetedTeleportCondition);
            aiStateMachine.AddTransition(randomTeleportationState, idleState, randomTeleportToIdleCondition);
            aiStateMachine.AddTransition(idleState, randomTeleportationState, idleToRandomTeleportCondition);

            ITargetSelector targetSelector = new TargetSelector(entity,
                TargetComparisonConditions.WithLowestHealth,
                TargetSelectionConditions.NotSource,
                TargetSelectionConditions.HasHealth,
                TargetSelectionConditions.CanTakeDamage,
                TargetSelectionConditions.NotDead,
                TargetSelectionConditions.NotOnTheSameTeam
            );

            FindTargetState findTargetState = new(entity, targetSelector, _entitiesLiveContext);
            AIParallelState parallelState = new(findTargetState, aiStateMachine);

            AIStateMachine parallelStateMachine = new();
            parallelStateMachine.AddState(parallelState);

            return parallelStateMachine;
        }
    }
}