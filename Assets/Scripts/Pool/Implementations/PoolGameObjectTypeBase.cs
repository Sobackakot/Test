using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lucky38.UnitReact.Pool
{
    public class PoolGameObjectTypeBase<T> : IDisposable where T : class
    {
        // Словарь очередей по ключу (например, ConfigID)
        private readonly Dictionary<int, Stack<T>> _pools = new();

        // Трекер для защиты от повторного возврата одного и того же объекта в пул
        private readonly HashSet<T> _inPoolTracker = new();

        protected Transform PoolRoot { get; private set; }

        public void InitializePoolGameObject()
        {
            var go = new GameObject($"[{typeof(T).Name}_Pool_Root]");
            go.SetActive(false);
            PoolRoot = go.transform;
        }

        protected T Rent(int key)
        {
            if (!_pools.TryGetValue(key, out var pool) || pool.Count == 0)
            {
                return null;
            }

            var element = pool.Pop();
            _inPoolTracker.Remove(element);

            if (element is not MonoBehaviour mono || mono == null)
            {
                return null;
            }

            return element;
        }

        protected bool TryRelease(int key, T element)
        {
            if (element == null || _inPoolTracker.Contains(element))
                return false;

            if (element is IReleasable releasable)
            {
                releasable.Release();
            }

            PushInternal(key, element);
            return true;
        }

        protected void Push(int key, T element)
        {
            if (element == null || _inPoolTracker.Contains(element))
                return;

            PushInternal(key, element);
        }
         
        private void PushInternal(int key, T element)
        {
            if (!_pools.TryGetValue(key, out var pool))
            {
                pool = new Stack<T>();
                _pools[key] = pool;
            }

            pool.Push(element);
            _inPoolTracker.Add(element);
        }

        public virtual void Dispose()
        {
            _inPoolTracker.Clear();

            foreach (var pool in _pools.Values)
            {
                while (pool.Count > 0)
                {
                    var element = pool.Pop();
                    if (element is MonoBehaviour mono && mono != null)
                    {
                        GameObject.Destroy(mono.gameObject);
                    }
                }
            }
            _pools.Clear();

            if (PoolRoot != null)
                GameObject.Destroy(PoolRoot.gameObject);
        }
    }
}