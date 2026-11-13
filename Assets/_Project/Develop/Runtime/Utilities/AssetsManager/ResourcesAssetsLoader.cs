#region

using JetBrains.Annotations;
using UnityEngine;

#endregion

namespace Runtime.Utilities.AssetsManager
{
    public class ResourcesAssetsLoader
    {
        public T Load<T>([PathReference] string resourcesPath) where T : Object
        {
            return Resources.Load<T>(resourcesPath);
        }
    }
}