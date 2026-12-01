using Lucky38.SharedGame.Poolable;
using System;
using System.Collections.Generic;

namespace Lucky38.UnitReact.Pool
{
    public class PoolObjectClass<T> : IDisposable where T: class
    { 
        private readonly Stack<T> _pool = new();
        private readonly HashSet<T> _inPoolTracker = new();
         
        protected T Rent()
        {
            if (_pool.Count > 0)
            {
                var model = _pool.Pop();
                _inPoolTracker.Remove(model);
                if (model == null) return null;
                return model;
            }
            return null;
        }
      
        protected bool TryRelease(T element)
        {
            if (element == null || _inPoolTracker.Contains(element)) 
                return false;

            if (element is IReleasable releasable)
            {
                releasable.Release();
            }

            _pool.Push(element);
            _inPoolTracker.Add(element);
            return true;
        }
        public void Dispose()
        {
            _inPoolTracker.Clear();
            _pool.Clear();
        } 
    }
    
}