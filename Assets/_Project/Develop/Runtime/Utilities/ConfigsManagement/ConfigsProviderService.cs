#region

using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;

#endregion

namespace Runtime.Utilities.ConfigsManagement
{
    public class ConfigsProviderService
    {
        private readonly Dictionary<Type, object> _configs = new();

        private readonly IConfigsLoader[] _configsLoaders;

        public ConfigsProviderService(params IConfigsLoader[] loaders)
        {
            _configsLoaders = loaders;
        }

        public IEnumerator LoadAsync()
        {
            _configs.Clear();

            foreach (IConfigsLoader loader in _configsLoaders)
            {
                yield return loader.LoadAsync(loadedConfig => _configs.AddRange(loadedConfig));
            }
        }

        public T GetConfig<T>() where T : class
        {
            if (_configs.ContainsKey(typeof(T)) == false)
                throw new InvalidOperationException($"Not found config {typeof(T)}");

            return (T)_configs[typeof(T)];
        }
    }
}