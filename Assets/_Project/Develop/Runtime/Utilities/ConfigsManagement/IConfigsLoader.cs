#region

using System;
using System.Collections;
using System.Collections.Generic;

#endregion

namespace Runtime.Utilities.ConfigsManagement
{
    public interface IConfigsLoader
    {
        public IEnumerator LoadAsync(Action<Dictionary<Type, object>> onConfigsLoaded);
    }
}