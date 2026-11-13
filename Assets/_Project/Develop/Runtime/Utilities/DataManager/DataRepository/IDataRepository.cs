#region

using System;
using System.Collections;

#endregion

namespace Runtime.Utilities.DataManager.DataRepository
{
    public interface IDataRepository
    {
        public IEnumerator Read(string key, Action<string> onRead);
        public IEnumerator Write(string key, string serializedData);
        public IEnumerator Remove(string key);
        public IEnumerator Exists(string key, Action<bool> onExists);
    }
}