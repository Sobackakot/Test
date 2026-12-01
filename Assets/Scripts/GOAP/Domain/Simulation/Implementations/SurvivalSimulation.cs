using System.Text;
using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Contracts.Agent;
using Lucky38.Survival.Contracts.Config;
using Lucky38.Survival.Contracts.Event;
using Lucky38.Survival.Contracts.Goal;
using Lucky38.Survival.Contracts.Plan;
using Lucky38.Survival.Contracts.Random;
using Lucky38.Survival.Contracts.World;
using Lucky38.Survival.Domain.Action;
using Lucky38.Survival.Domain.Goal;
using Lucky38.Survival.Domain.Plan;
using Lucky38.Survival.Domain.Rule;
using Lucky38.Survival.Domain.Transaction;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Simulation
{
    public sealed class SurvivalSimulation : ISurvivalSimulation
    {
        private readonly IRandomSource _random;
        private readonly SurvivalBalanceMapper _mapper;
        private readonly WorldFactory _worlds;
        private readonly WorldSnapshotWriter _writer;
        private readonly ActionCatalog _actions;
        private readonly GoalProcessor _goals;
        private readonly GoapPlanner _planner;
        private readonly ClockRulePipeline _clock;
        private readonly ActionExecutionProcessor _execution;
        private readonly SurvivalSession _session;
        private readonly StateCommitProcessor _commits;
        private readonly WorldPool _copies;

        internal SurvivalSimulation(
            IRandomSource random,
            SurvivalBalanceMapper mapper,
            WorldFactory worlds,
            WorldSnapshotWriter writer,
            ActionCatalog actions,
            GoalProcessor goals,
            GoapPlanner planner,
            ClockRulePipeline clock,
            ActionExecutionProcessor execution,
            SurvivalSession session,
            StateCommitProcessor commits,
            WorldPool copies)
        {
            _random = random;
            _mapper = mapper;
            _worlds = worlds;
            _writer = writer;
            _actions = actions;
            _goals = goals;
            _planner = planner;
            _clock = clock;
            _execution = execution;
            _session = session;
            _commits = commits;
            _copies = copies;
        }

        public void Reset(SurvivalBalanceSnapshot balance)
        {
            _session.Balance = _mapper.Map(balance);
            _random.Reseed(_session.Balance.RandomSeed);
            WorldState world = _copies.RentState();
            _worlds.Fill(world, _session.Balance);
            _commits.Run(world, SurvivalEventKind.None, string.Empty, ActionKind.None, GoalKind.None);
            _copies.Return(world);
        }

        public void Subscribe(ISurvivalSessionListener listener)
        {
            _session.Aggregate.Subscribe(listener);
        }

        public void Unsubscribe(ISurvivalSessionListener listener)
        {
            _session.Aggregate.Unsubscribe(listener);
        }

        public SurvivalSessionSnapshot CaptureWorld()
        {
            return _writer.Write(_session.Aggregate.Model, _session.Balance, _session.Aggregate.Sequence);
        }

        public void AdvanceClock(float deltaSeconds, ActionKind action, bool idle)
        {
            if (_session.Balance == null) return;
            WorldState next = _copies.RentCopy(_session.Aggregate.Model);
            string crossing = _clock.Advance(next, _actions.Find(action), idle, deltaSeconds, _session.Balance);
            SurvivalEventKind kind = string.IsNullOrEmpty(crossing) ? SurvivalEventKind.None : SurvivalEventKind.VitalCrossed;
            _commits.Run(next, kind, crossing, action, GoalKind.None);
            _copies.Return(next);
        }

        public GoalDecision SelectGoal()
        {
            if (_session.Balance == null) return new GoalDecision { HasGoal = false, Name = string.Empty };
            return _goals.Select(_session.Aggregate.Model, _session.Balance);
        }

        public bool IsSatisfied(GoalDecision goal)
        {
            if (_session.Balance == null) return true;
            return _goals.IsSatisfied(_session.Aggregate.Model, goal, _session.Balance);
        }

        public PlanResult BuildPlan(GoalDecision goal)
        {
            var empty = new PlanResult { Steps = new ActionKind[0], StepNames = new string[0] };
            if (_session.Balance == null || goal == null || !goal.HasGoal) return empty;
            return _planner.Build(_session.Aggregate.Model, goal, _session.Balance);
        }

        public ActionStart Begin(ActionKind action)
        {
            return _execution.Begin(action);
        }

        public ActionReport Complete(ActionKind action)
        {
            return _execution.Complete(action);
        }

        public void NotifyGoal(GoalDecision goal)
        {
            if (goal == null || !goal.HasGoal) return;
            _session.Aggregate.Fire(SurvivalEventKind.GoalSelected, "Цель: " + goal.Name, ActionKind.None, goal.Kind);
        }

        public void NotifyPlan(PlanResult plan)
        {
            bool found = plan != null && plan.Found && plan.StepNames != null && plan.StepNames.Length > 0;
            string text = found ? "План: " + Join(plan.StepNames) : "План не найден";
            SurvivalEventKind kind = found ? SurvivalEventKind.PlanBuilt : SurvivalEventKind.Rejected;
            _session.Aggregate.Fire(kind, text, ActionKind.None, GoalKind.None);
        }

        public void NotifyActionStarted(ActionKind action, string name)
        {
            _session.Aggregate.Fire(SurvivalEventKind.ActionStarted, (name ?? "Действие") + " начато", action, GoalKind.None);
        }

        public void NotifyExhausted()
        {
            _session.Aggregate.Fire(SurvivalEventKind.Exhausted, "Агент истощён", ActionKind.None, GoalKind.None);
        }

        private string Join(string[] names)
        {
            if (names == null || names.Length == 0) return string.Empty;
            var builder = new StringBuilder();
            for (int i = 0; i < names.Length; i++)
            {
                if (i > 0) builder.Append(" → ");
                builder.Append(names[i]);
            }
            return builder.ToString();
        }
    }
}
