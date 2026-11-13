#region

using System;
using System.Collections;
using System.Collections.Generic;
using Runtime.Configs.Meta;
using Runtime.Utilities.AssetsManager;
using UnityEngine;

#endregion

namespace Runtime.Utilities.ConfigsManagement
{
    public class ResourcesConfigsLoader : IConfigsLoader
    {
        private readonly ResourcesAssetsLoader _resources;

        private readonly ConfigPaths _configResourcesPath = new()
        {
            { typeof(StartWalletConfig), "Configs/Meta/Wallet/StartWalletConfig" },
            { typeof(CurrencyIconConfig), "Configs/Meta/Wallet/CurrencyIconConfig" },
            { typeof(LevelsListConfig), "Configs/Gameplay/Levels/LevelsListConfig" }
        };

        public ResourcesConfigsLoader(ResourcesAssetsLoader resources)
        {
            _resources = resources;
        }

        public IEnumerator LoadAsync(Action<Dictionary<Type, object>> onConfigsLoaded)
        {
            Dictionary<Type, object> loadedConfigs = new();

            foreach (KeyValuePair<Type, string> configPath in _configResourcesPath)
            {
                ScriptableObject config = _resources.Load<ScriptableObject>(configPath.Value);
                loadedConfigs.Add(configPath.Key, config);

                yield return null;
            }

            onConfigsLoaded?.Invoke(loadedConfigs);
        }
    }
}