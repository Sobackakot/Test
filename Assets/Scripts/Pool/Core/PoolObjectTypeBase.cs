using Lucky38.SharedGame.Poolable;
using System;
using System.Collections.Generic;

namespace Lucky38.UnitReact.Pool
{
    /// <summary>
    /// Base key-partitioned object pool for reference types.
    /// </summary>
    public abstract class PoolObjectTypeBase<T> : IDisposable where T : class
    {
        private readonly Dictionary<int, Stack<T>> _pools = new();
        private readonly HashSet<T> _inPoolTracker = new();

        protected T Rent(int key)
        {
            if (_pools.TryGetValue(key, out var stack) && stack.Count > 0)
            {
                var element = stack.Pop();
                _inPoolTracker.Remove(element);
                return element;
            }

            return null;
        }

        protected bool TryRelease(int key, T element)
        {
            if (element == null || _inPoolTracker.Contains(element))
                return false;

            if (element is IReleasable releasable)
                releasable.Release();

            if (!_pools.TryGetValue(key, out var stack))
            {
                stack = new Stack<T>();
                _pools[key] = stack;
            }

            stack.Push(element);
            _inPoolTracker.Add(element);
            return true;
        }

        public virtual void Dispose()
        {
            _inPoolTracker.Clear();
            _pools.Clear();
        }
    }
}
