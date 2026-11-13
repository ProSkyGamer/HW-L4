#region

using System;
using System.Collections;
using Runtime.Utilities.DataManager.DataRepository;
using Runtime.Utilities.DataManager.KeysStorage;
using Runtime.Utilities.DataManager.Serializers;

#endregion

namespace Runtime.Utilities.DataManager
{
    public class SaveLoadService : ISaveLoadService
    {
        private readonly IDataSerializer _serializer;
        private readonly IDataKeysStorage _keys;
        private readonly IDataRepository _repository;

        public SaveLoadService(IDataSerializer serializer, IDataKeysStorage keys, IDataRepository repository)
        {
            _serializer = serializer;
            _keys = keys;
            _repository = repository;
        }

        public IEnumerator Load<TData>(Action<TData> onLoad) where TData : ISaveData
        {
            string key = _keys.GetKeyFor<TData>();
            string serializedData = "";

            yield return _repository.Read(key, result => serializedData = result);

            TData data = _serializer.Deserialize<TData>(serializedData);

            onLoad(data);
        }

        public IEnumerator Save<TData>(TData data) where TData : ISaveData
        {
            string serializedData = _serializer.Serialize(data);
            string key = _keys.GetKeyFor<TData>();

            yield return _repository.Write(key, serializedData);
        }

        public IEnumerator Remove<TData>() where TData : ISaveData
        {
            string key = _keys.GetKeyFor<TData>();

            yield return _repository.Remove(key);
        }

        public IEnumerator Exists<TData>(Action<bool> onExistsResult) where TData : ISaveData
        {
            string key = _keys.GetKeyFor<TData>();

            yield return _repository.Exists(key, result => onExistsResult?.Invoke(result));
        }
    }
}