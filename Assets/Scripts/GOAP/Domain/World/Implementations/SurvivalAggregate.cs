using System.Collections.Generic;
using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Contracts.Event;
using Lucky38.Survival.Contracts.Goal;
using Lucky38.Survival.Domain.Inventory;

namespace Lucky38.Survival.Domain.World
{
    internal sealed class SurvivalAggregate
    {
        private readonly List<ISurvivalSessionListener> _listeners = new List<ISurvivalSessionListener>();
        private readonly ItemPool _items;
        private int _sequence;

        public SurvivalAggregate(WorldState model, ItemPool items)
        {
            Model = model;
            _items = items;
        }

        public WorldState Model { get; }

        public int Sequence => _sequence;

        public void Subscribe(ISurvivalSessionListener listener)
        {
            if (listener == null || _listeners.Contains(listener)) return;
            _listeners.Add(listener);
        }

        public void Unsubscribe(ISurvivalSessionListener listener)
        {
            if (listener == null) return;
            _listeners.Remove(listener);
        }

        public bool TryReplace(WorldState next)
        {
            if (!IsValid(next)) return false;
            Model.CopyFrom(next, _items);
            return true;
        }

        public bool IsCurrentValid()
        {
            return IsValid(Model);
        }

        public void Fire(SurvivalEventKind kind, string message, ActionKind action, GoalKind goal)
        {
            if (kind == SurvivalEventKind.None) return;
            _sequence++;
            var data = new SurvivalEvent
            {
                SequenceNumber = _sequence,
                Kind = kind,
                Message = message ?? string.Empty,
                Action = action,
                Goal = goal
            };
            var listeners = _listeners.ToArray();
            for (int i = 0; i < listeners.Length; i++) listeners[i].OnSessionEvent(data);
        }

        public bool IsValid(WorldState state)
        {
            if (state == null || state.Inventory == null) return false;
            if (state.Hunger < 0f || state.Hunger > 100f) return false;
            if (state.Thirst < 0f || state.Thirst > 100f) return false;
            if (state.Energy < 0f || state.Energy > 100f) return false;
            if (state.RawFood < 0 || state.CookedFood < 0 || state.FoodReserve < 0) return false;
            if (state.Wood < 0 || state.Water < 0 || state.FireFuel < 0f) return false;
            return true;
        }
    }
}
