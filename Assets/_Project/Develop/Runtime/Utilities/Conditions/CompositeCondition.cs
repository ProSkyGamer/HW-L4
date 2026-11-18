#region

using System;
using System.Collections.Generic;

#endregion

namespace Runtime.Utilities.Conditions
{
    public class CompositeCondition : ICompositeCondition
    {
        private readonly Func<bool, bool, bool> _logicOperation;
        private readonly List<ICondition> _conditions = new();

        public CompositeCondition() : this(LogicOperation.And)
        {
        }

        public CompositeCondition(Func<bool, bool, bool> logicOperation)
        {
            _logicOperation = logicOperation;
        }

        public bool Evaluate()
        {
            bool methodResult = _conditions[0].Evaluate();

            for (int i = 1; i < _conditions.Count; i++)
            {
                bool currentResult = _conditions[i].Evaluate();
                methodResult = _logicOperation.Invoke(methodResult, currentResult);
            }

            return methodResult;
        }

        public ICompositeCondition Add(ICondition condition)
        {
            _conditions.Add(condition);

            return this;
        }

        public ICompositeCondition Remove(ICondition condition)
        {
            _conditions.Add(condition);

            return this;
        }
    }
}