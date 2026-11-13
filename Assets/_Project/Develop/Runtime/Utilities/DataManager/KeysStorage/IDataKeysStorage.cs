namespace Runtime.Utilities.DataManager.KeysStorage
{
    public interface IDataKeysStorage
    {
        public string GetKeyFor<TData>() where TData : ISaveData;
    }
}