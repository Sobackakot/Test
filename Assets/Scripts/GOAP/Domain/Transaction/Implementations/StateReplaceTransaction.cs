using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Contracts.Event;
using Lucky38.Survival.Contracts.Goal;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Transaction
{
    internal sealed class StateReplaceTransaction
    {
        private readonly SurvivalAggregate _aggregate;
        private readonly WorldState _after;
        private readonly WorldPool _worlds;
        private WorldState _before;
        private bool _applied;

        public StateReplaceTransaction(SurvivalAggregate aggregate, WorldState after, WorldPool worlds)
        {
            _aggregate = aggregate;
            _after = after;
            _worlds = worlds;
        }

        public bool Execute()
        {
            _before = _worlds.RentCopy(_aggregate.Model);
            _applied = _aggregate.TryReplace(_after);
            return _applied;
        }

        public void Undo()
        {
            if (!_applied) return;
            _aggregate.TryReplace(_before);
            _applied = false;
        }

        public bool Confirm()
        {
            return _applied && _aggregate.IsCurrentValid();
        }

        public void Commit(SurvivalEventKind kind, string message, ActionKind action, GoalKind goal)
        {
            if (!_applied) return;
            _aggregate.Fire(kind, message, action, goal);
        }

        public void Release()
        {
            if (_before == null) return;
            _worlds.Return(_before);
            _before = null;
        }
    }
}
