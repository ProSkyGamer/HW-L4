namespace Runtime.Utilities
{
    public class Buffer<T>
    {
        public T[] Items;
        public int Count;

        public Buffer(int length)
        {
            Items = new T[length];
            Count = 0;
        }
    }
}