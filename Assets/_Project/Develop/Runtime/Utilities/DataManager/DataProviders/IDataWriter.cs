namespace Runtime.Utilities.DataManager.DataProviders
{
    public interface IDataWriter<TData> where TData : ISaveData
    {
        public void WriteTo(TData data);
    }
}