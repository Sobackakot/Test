using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Contracts.Event;
using Lucky38.Survival.Contracts.Goal;
using Lucky38.Survival.Domain.World;
using Zenject;

namespace Lucky38.Survival.Domain.Transaction
{
    internal sealed class StateCommitProcessor
    {
        private readonly DiContainer _container;
        private readonly SurvivalAggregate _aggregate;
        private readonly WorldPool _worlds;

        public StateCommitProcessor(DiContainer container, SurvivalAggregate aggregate, WorldPool worlds)
        {
            _container = container;
            _aggregate = aggregate;
            _worlds = worlds;
        }

        public bool Run(WorldState after, SurvivalEventKind kind, string message, ActionKind action, GoalKind goal)
        {
            StateReplaceTransaction transaction = _container.Instantiate<StateReplaceTransaction>(new object[] { _aggregate, after, _worlds });
            bool committed = false;
            if (transaction.Execute())
            {
                if (transaction.Confirm())
                {
                    transaction.Commit(kind, message, action, goal);
                    committed = true;
                }
                else
                {
                    transaction.Undo();
                }
            }
            transaction.Release();
            return committed;
        }
    }
}
