#region

using System;

#endregion

namespace Runtime.Utilities.Conditions
{
    public class LogicOperation
    {
        public static Func<bool, bool, bool> And => AndFunc;

        private static bool AndFunc(bool arg1, bool arg2)
        {
            return arg1 && arg2;
        }

        public static Func<bool, bool, bool> Or => OrFunc;

        private static bool OrFunc(bool arg1, bool arg2)
        {
            return arg1 || arg2;
        }
    }
}