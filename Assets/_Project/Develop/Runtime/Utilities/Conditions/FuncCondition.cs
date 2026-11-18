#region

using System;

#endregion

namespace Runtime.Utilities.Conditions
{
    public class FuncCondition : ICondition
    {
        private readonly Func<bool> _condition;

        public FuncCondition(Func<bool> condition)
        {
            _condition = condition;
        }

        public bool Evaluate()
        {
            return _condition.Invoke();
        }
    }
}