#region

using System;
using System.Collections;
using System.IO;

#endregion

namespace Runtime.Utilities.DataManager.DataRepository
{
    public class LocalFileDataRepository : IDataRepository
    {
        private readonly string _folderPath;
        private readonly string _saveFileExtension;

        public LocalFileDataRepository(string folderPath, string saveFileExtension)
        {
            _folderPath = folderPath;
            _saveFileExtension = saveFileExtension;
        }

        public IEnumerator Read(string key, Action<string> onRead)
        {
            string text = File.ReadAllText(GetFullPathFor(key));

            onRead?.Invoke(text);

            yield break;
        }

        public IEnumerator Write(string key, string serializedData)
        {
            File.WriteAllText(GetFullPathFor(key), serializedData);

            yield break;
        }

        public IEnumerator Remove(string key)
        {
            File.Delete(GetFullPathFor(key));

            yield break;
        }

        public IEnumerator Exists(string key, Action<bool> onExists)
        {
            bool exists = File.Exists(GetFullPathFor(key));

            onExists?.Invoke(exists);

            yield break;
        }

        private string GetFullPathFor(string key)
        {
            return $"{Path.Combine(_folderPath, key)}.{_saveFileExtension}";
        }
    }
}