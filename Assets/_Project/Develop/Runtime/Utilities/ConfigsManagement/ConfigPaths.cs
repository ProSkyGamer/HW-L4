#region

using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;

#endregion

namespace Runtime.Utilities.ConfigsManagement
{
    public class ConfigPaths : IEnumerable<KeyValuePair<Type, string>>
    {
        private readonly Dictionary<Type, string> _map = new();

        public void Add(Type type, [PathReference("~/Assets/_Project/Resources")] string path)
        {
            _map.Add(type, path);
        }

        public string Get<T>()
        {
            return _map[typeof(T)];
        }

        public IEnumerator<KeyValuePair<Type, string>> GetEnumerator()
        {
            return _map.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}