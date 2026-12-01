using System.Collections.Generic;
using Lucky38.Survival.Contracts.Inventory;

namespace Lucky38.Survival.Domain.Inventory
{
    internal sealed class InventoryModel
    {
        private readonly List<ItemModel> _items = new List<ItemModel>();
        private ItemPool _pool;

        public void Attach(ItemPool pool)
        {
            _pool = pool;
        }

        public int CountAll => _items.Count;

        public void Add(ItemModel item)
        {
            if (item == null) return;
            _items.Add(item);
        }

        public void Remove(ItemModel item)
        {
            if (item == null) return;
            if (!_items.Remove(item)) return;
            Release(item);
        }

        public bool RemoveOne(ItemKind kind)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Kind != kind || _items[i].IsBroken) continue;
                ItemModel item = _items[i];
                _items.RemoveAt(i);
                Release(item);
                return true;
            }
            return false;
        }

        public void RemoveBroken()
        {
            for (int i = _items.Count - 1; i >= 0; i--)
            {
                if (!_items[i].IsBroken) continue;
                ItemModel item = _items[i];
                _items.RemoveAt(i);
                Release(item);
            }
        }

        public void ReleaseAll()
        {
            for (int i = 0; i < _items.Count; i++) Release(_items[i]);
            _items.Clear();
        }

        public bool Has(ItemKind kind)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Kind == kind && !_items[i].IsBroken) return true;
            }
            return false;
        }

        public int Count(ItemKind kind)
        {
            int count = 0;
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Kind == kind && !_items[i].IsBroken) count++;
            }
            return count;
        }

        public ItemModel GetBest(ItemKind[] kinds)
        {
            if (kinds == null || kinds.Length == 0) return null;
            ItemModel best = null;
            for (int i = 0; i < _items.Count; i++)
            {
                ItemModel item = _items[i];
                if (item.IsBroken || !HasKind(kinds, item.Kind)) continue;
                if (best == null || item.Quality > best.Quality) best = item;
            }
            return best;
        }

        public int Signature()
        {
            int hash = _items.Count;
            for (int i = 0; i < _items.Count; i++)
            {
                hash = unchecked(hash * 31 + (int)_items[i].Kind);
                hash = unchecked(hash * 31 + (_items[i].IsBroken ? 1 : 0));
            }
            return hash;
        }

        public ItemSnapshot[] ToSnapshots()
        {
            var result = new ItemSnapshot[_items.Count];
            for (int i = 0; i < _items.Count; i++)
            {
                result[i].Kind = _items[i].Kind;
                result[i].Quality = _items[i].Quality;
                result[i].Durability = _items[i].Durability;
            }
            return result;
        }

        public void CopyFrom(InventoryModel other)
        {
            ReleaseAll();
            if (other == null) return;
            for (int i = 0; i < other._items.Count; i++)
            {
                ItemModel source = other._items[i];
                _items.Add(_pool != null ? _pool.RentLike(source) : source);
            }
        }

        private void Release(ItemModel item)
        {
            if (_pool == null || item == null) return;
            _pool.Return(item);
        }

        private bool HasKind(ItemKind[] kinds, ItemKind kind)
        {
            for (int i = 0; i < kinds.Length; i++)
            {
                if (kinds[i] == kind) return true;
            }
            return false;
        }
    }
}
