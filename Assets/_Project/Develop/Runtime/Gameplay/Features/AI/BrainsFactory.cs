#region

using System;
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

        public StateMachineBrain CreateGhostRandomTeleportBrainFor(Entity entity)
        {
            return CreateBrainFor(entity, CreateRandomTeleportStateMachine(entity));
        }

        public StateMachineBrain CreateGhostTargetedTeleportBrainFor(Entity entity)
        {
            return CreateBrainFor(entity, CreateTargetedTeleportStateMachine(entity));
        }

        public StateMachineBrain CreateHeroBrainFor(Entity entity)
        {
            return CreateBrainFor(entity, CreateHeroStateMachine(entity));
        }

        private StateMachineBrain CreateBrainFor(Entity entity, AIStateMachine stateMachine)
        {
            StateMachineBrain brain = new(stateMachine);

            _brainsContext.SetFor(entity, brain);

            return brain;
        }

        private AIStateMachine CreateRandomTeleportStateMachine(Entity entity)
        {
            IdleState idleState = new();
            RandomTeleportState randomTeleportState = new(entity);

            AIStateMachine stateMachine = new();
            stateMachine.AddState(idleState);
            stateMachine.AddState(randomTeleportState);

            stateMachine.AddTransition(idleState, randomTeleportState, Condition(() => CanTeleport(entity)));
            stateMachine.AddTransition(randomTeleportState, idleState, Condition(() => true));

            return stateMachine;
        }

        private AIStateMachine CreateTargetedTeleportStateMachine(Entity entity)
        {
            IdleState idleState = new();
            TargetedTeleportState targetedTeleportState = new(entity);
            AroundTargetTeleportState aroundTargetTeleportState = new(entity);

            bool HasTarget() => entity.CurrentTarget.Value != null;

            bool HasEnoughEnergyReserve() =>
                (float)entity.CurrentEnergy.Value / entity.MaxEnergy.Value >= entity.ReservedEnergyPercentage.Value;

            bool IsTargetFarEnough() =>
                (entity.CurrentTarget.Value.Transform.position - entity.Transform.position).magnitude >
                entity.AroundTargetTeleportMinSwitchDistance.Value;

            bool CanStartTeleport() => CanTeleport(entity) && HasEnoughEnergyReserve() && HasTarget();

            AIStateMachine stateMachine = new();
            stateMachine.AddState(idleState);
            stateMachine.AddState(targetedTeleportState);
            stateMachine.AddState(aroundTargetTeleportState);

            stateMachine.AddTransition(idleState, targetedTeleportState, Condition(() => CanStartTeleport() && IsTargetFarEnough()));
            stateMachine.AddTransition(idleState, aroundTargetTeleportState, Condition(() => CanStartTeleport() && IsTargetFarEnough() == false));

            stateMachine.AddTransition(targetedTeleportState, idleState, Condition(() => true));
            stateMachine.AddTransition(aroundTargetTeleportState, idleState, Condition(() => true));

            ITargetSelector targetSelector = new TargetSelector(entity,
                TargetComparisonConditions.WithLowestHealth,
                TargetSelectionConditions.NotSource,
                TargetSelectionConditions.HasHealth,
                TargetSelectionConditions.CanTakeDamage,
                TargetSelectionConditions.NotDead,
                TargetSelectionConditions.NotOnTheSameTeam
            );

            FindTargetState findTargetState = new(entity, targetSelector, _entitiesLiveContext);
            AIParallelState parallelState = new(findTargetState, stateMachine);

            AIStateMachine parallelStateMachine = new();
            parallelStateMachine.AddState(parallelState);

            return parallelStateMachine;
        }

        private AIStateMachine CreateHeroStateMachine(Entity entity)
        {
            HeroIdleState idleState = new(entity);
            AttackState attackState = new(entity);
            AttackCooldownState attackCooldownState = new(entity);

            bool IsAttackTimeOver() => entity.AttackProcessCurrentTime.Value >= entity.AttackProcessInitialTime.Value;

            AIStateMachine stateMachine = new();
            stateMachine.AddState(idleState);
            stateMachine.AddState(attackState);
            stateMachine.AddState(attackCooldownState);

            stateMachine.AddTransition(idleState, attackState, Condition(() => idleState.IsAttackRequested && entity.CanStartAttack.Evaluate()));

            stateMachine.AddTransition(attackState, idleState, Condition(() => IsAttackTimeOver() == false && entity.MustCancelAttack.Evaluate()));
            stateMachine.AddTransition(attackState, attackCooldownState, Condition(IsAttackTimeOver));

            stateMachine.AddTransition(attackCooldownState, idleState, Condition(() => entity.AttackCooldownCurrentTime.Value <= 0f));

            return stateMachine;
        }

        private static bool CanTeleport(Entity entity)
        {
            return entity.IsTeleportAvailable.Evaluate() && entity.CanTeleportNow.Evaluate();
        }

        private static ICompositeCondition Condition(Func<bool> predicate)
        {
            return new CompositeCondition().Add(new FuncCondition(predicate));
        }
    }
}
