#region

using System;

#endregion

namespace Runtime.Utilities.Reactive
{
    public class Subscriber<T, K> : IDisposable
    {
        private readonly Action<T, K> _handler;
        private readonly Action<Subscriber<T, K>> _onDispose;

        public Subscriber(Action<T, K> handler, Action<Subscriber<T, K>> onDispose)
        {
            _handler = handler;
            _onDispose = onDispose;
        }

        public void Invoke(T value, K key)
        {
            _handler?.Invoke(value, key);
        }

        public void Dispose()
        {
            _onDispose?.Invoke(this);
        }
    }
}