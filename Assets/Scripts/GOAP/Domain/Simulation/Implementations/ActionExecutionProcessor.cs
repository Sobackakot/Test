using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Contracts.Event;
using Lucky38.Survival.Contracts.Goal;
using Lucky38.Survival.Contracts.Random;
using Lucky38.Survival.Domain.Action;
using Lucky38.Survival.Domain.Rule;
using Lucky38.Survival.Domain.Transaction;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Simulation
{
    internal sealed class ActionExecutionProcessor
    {
        private readonly SurvivalSession _session;
        private readonly ActionCatalog _actions;
        private readonly ActionMath _math;
        private readonly FailureRule _failure;
        private readonly IRandomSource _random;
        private readonly StateCommitProcessor _commits;
        private readonly WorldPool _worlds;

        public ActionExecutionProcessor(
            SurvivalSession session,
            ActionCatalog actions,
            ActionMath math,
            FailureRule failure,
            IRandomSource random,
            StateCommitProcessor commits,
            WorldPool worlds)
        {
            _session = session;
            _actions = actions;
            _math = math;
            _failure = failure;
            _random = random;
            _commits = commits;
            _worlds = worlds;
        }

        public ActionStart Begin(ActionKind action)
        {
            var start = new ActionStart();
            IActionLogic logic = _actions.Find(action);
            if (logic == null || _session.Balance == null || !logic.CheckPreconditions(_session.Aggregate.Model))
            {
                start.Reason = "Нельзя начать";
                return start;
            }
            start.Accepted = true;
            start.Duration = _math.Duration(logic.BaseDuration, logic.ResolveQuality(_session.Aggregate.Model));
            start.Reason = logic.Name;
            return start;
        }

        public ActionReport Complete(ActionKind action)
        {
            var report = new ActionReport();
            IActionLogic logic = _actions.Find(action);
            if (logic == null || _session.Balance == null)
            {
                report.Message = "Действие не найдено";
                return report;
            }
            if (!logic.CheckPreconditions(_session.Aggregate.Model))
            {
                report.Message = logic.Name + ": условия потеряны";
                _session.Aggregate.Fire(SurvivalEventKind.Rejected, report.Message, action, GoalKind.None);
                return report;
            }

            WorldState after = _worlds.RentCopy(_session.Aggregate.Model);
            float quality = logic.ResolveQuality(after);
            float fatigue = after.Energy <= 20f ? 0.15f : 0f;
            bool success = _random.NextFloat() >= _math.FailChance(logic.BaseFailChance, quality, fatigue);
            if (success) logic.ApplyEffects(after);
            else _failure.Apply(after, logic.RequiredTools, _session.Balance);

            string message = success ? logic.Name + " выполнено" : logic.Name + " сорвалось";
            SurvivalEventKind kind = success ? SurvivalEventKind.ActionCommitted : SurvivalEventKind.ActionFailed;
            bool committed = _commits.Run(after, kind, message, action, GoalKind.None);
            _worlds.Return(after);
            report.Accepted = committed;
            report.Succeeded = committed && success;
            report.Message = committed ? message : logic.Name + " отклонено";
            if (!committed) _session.Aggregate.Fire(SurvivalEventKind.Rejected, report.Message, action, GoalKind.None);
            return report;
        }
    }
}
