#region

using System.Collections.Generic;
using Runtime.Gameplay.EntitiesCore;

#endregion

namespace Runtime.Gameplay.Features.TargetSelection
{
    public class TargetSelector : ITargetSelector
    {
        private readonly Entity _source;
        private readonly TargetsComparisonCondition _comparisonConditions;
        private readonly List<TargetSelectionCondition> _selectionConditions;

        public TargetSelector(Entity source, TargetsComparisonCondition targetComparisonCondition,
            params TargetSelectionCondition[] targetSelectionConditions)
        {
            _source = source;
            _comparisonConditions = targetComparisonCondition;
            _selectionConditions = new List<TargetSelectionCondition>(targetSelectionConditions);
        }

        public bool TrySelectTargetFrom(IEnumerable<Entity> entities, out Entity foundTarget)
        {
            // я вот сижу думаю а не лучше ли забить все эти условия каким-то делегатом
            // и передавать извне, по типу того как в какой-то прошлой домашке с причиной смерти врагов было
            // тогда получится универсальный класс поиска entity по нужным тебе условиям

            // P.S. ну первый вариант выглядел совсем уродски, поэтому сделал как и написал выше

            foundTarget = null;
            List<Entity> selectedTargets = new();

            foreach (Entity entity in entities)
            {
                bool isMeetsConditions = true;

                foreach (TargetSelectionCondition condition in _selectionConditions)
                {
                    if (condition.Invoke(_source, entity) == false)
                    {
                        isMeetsConditions = false;

                        break;
                    }
                }

                if (isMeetsConditions)
                    selectedTargets.Add(entity);
            }

            if (selectedTargets.Count == 1)
            {
                foundTarget = selectedTargets[0];
            }
            else if (selectedTargets.Count > 1)
            {
                foundTarget = _comparisonConditions.Invoke(_source, selectedTargets[0], selectedTargets[1]);

                for (int i = 2; i < selectedTargets.Count; i++)
                    foundTarget = _comparisonConditions.Invoke(_source, foundTarget, selectedTargets[i]);
            }

            return foundTarget != null;
        }
    }
}