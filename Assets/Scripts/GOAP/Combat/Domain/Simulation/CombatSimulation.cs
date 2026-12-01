using Lucky38.Combat.Contracts.Action;
using Lucky38.Combat.Contracts.Agent;
using Lucky38.Combat.Contracts.Goal;
using Lucky38.Combat.Contracts.Plan;
using Lucky38.Combat.Contracts.Sense;
using Lucky38.Combat.Domain.Action;
using Lucky38.Combat.Domain.Goal;
using Lucky38.Combat.Domain.Plan;
using Lucky38.Combat.Domain.World;

namespace Lucky38.Combat.Domain.Simulation
{
    public sealed class CombatSimulation : ICombatSimulation
    {
        private readonly CombatState _state;
        private readonly CombatActionCatalog _actions;
        private readonly CombatGoalProcessor _goals;
        private readonly CombatPlanner _planner;

        internal CombatSimulation(CombatState state, CombatActionCatalog actions, CombatGoalProcessor goals, CombatPlanner planner)
        {
            _state = state;
            _actions = actions;
            _goals = goals;
            _planner = planner;
        }

        public void ApplySense(CombatSenseSnapshot sense)
        {
            _state.ApplySense(sense);
        }

        public CombatSenseSnapshot Capture()
        {
            return _state.ToSense();
        }

        public CombatGoalDecision Select()
        {
            return _goals.Select(_state);
        }

        public CombatPlanResult Build(CombatGoalDecision decision)
        {
            return _planner.Build(_state, decision);
        }

        public bool CanExecute(CombatActionKind kind)
        {
            ICombatAction action = _actions.Find(kind);
            return action != null && action.CanExecute(_state);
        }

        public bool ShouldBreak(CombatActionKind kind)
        {
            ICombatAction action = _actions.Find(kind);
            return action != null && action.ShouldBreak(_state);
        }

        public string ActionName(CombatActionKind kind)
        {
            ICombatAction action = _actions.Find(kind);
            return action == null ? string.Empty : action.Name;
        }
    }
}
