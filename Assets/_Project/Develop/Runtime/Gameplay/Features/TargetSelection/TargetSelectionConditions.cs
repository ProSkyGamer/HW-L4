#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Features.ApplyDamage;
using Runtime.Gameplay.Features.HealthFeature;
using Runtime.Gameplay.Features.Team;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.TargetSelection
{
    public delegate bool TargetSelectionCondition(Entity source, Entity target);

    public class TargetSelectionConditions
    {
        public static TargetSelectionCondition NotSource => (source, target) => source != target;
        public static TargetSelectionCondition CanTakeDamage => (source, target) => target.HasComponent<ApplyDamageRequest>();

        public static TargetSelectionCondition HasHealth => (source, target) => target.HasComponent<CurrentHealth>();

        public static TargetSelectionCondition NotOnTheSameTeam => (source, target) =>
            source.TryGetEntityTeam(out ReactiveVariable<Teams> sourceTeam) && target.TryGetEntityTeam(out ReactiveVariable<Teams> entityTeam) &&
            sourceTeam.Value != entityTeam.Value;

        public static TargetSelectionCondition NotDead =>
            (source, target) => target.TryGetIsDead(out ReactiveVariable<bool> isTargetDead) == false || isTargetDead.Value == false;
    }
}