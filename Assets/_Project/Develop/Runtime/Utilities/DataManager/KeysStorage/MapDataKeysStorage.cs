#region

using System;
using System.Collections.Generic;

#endregion

namespace Runtime.Utilities.DataManager.KeysStorage
{
    public class MapDataKeysStorage : IDataKeysStorage
    {
        private readonly Dictionary<Type, string> _keys = new()
        {
            { typeof(PlayerData), "PlayerData" }
        };

        public string GetKeyFor<TData>() where TData : ISaveData
        {
            return _keys[typeof(TData)];
        }
    }
}