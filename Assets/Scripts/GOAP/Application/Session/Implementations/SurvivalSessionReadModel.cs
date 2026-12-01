using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Contracts.Agent;
using Lucky38.Survival.Contracts.View;
using Lucky38.Survival.Contracts.World;

namespace Lucky38.Survival.Application.Session
{
    public sealed class SurvivalSessionReadModel : ISurvivalSessionRead
    {
        private readonly ISurvivalSimulation _simulation;
        private readonly SurvivalSessionState _state;
        private readonly SurvivalEventLog _log;

        public SurvivalSessionReadModel(ISurvivalSimulation simulation, SurvivalSessionState state, SurvivalEventLog log)
        {
            _simulation = simulation;
            _state = state;
            _log = log;
        }

        public SurvivalSessionSnapshot Capture()
        {
            SurvivalSessionSnapshot snapshot = _simulation.CaptureWorld();
            snapshot.IsRunning = _state.Running;
            snapshot.Goal = _state.Goal != null ? _state.Goal.Kind : default;
            snapshot.GoalName = _state.Goal != null ? _state.Goal.Name : string.Empty;
            snapshot.Action = CurrentAction();
            snapshot.ActionName = _state.ActionName ?? string.Empty;
            snapshot.PlanText = BuildPlan();
            snapshot.LogText = _log.Dump();
            return snapshot;
        }

        private ActionKind CurrentAction()
        {
            if (!_state.Busy || _state.Plan == null || _state.Plan.Steps == null) return ActionKind.None;
            if (_state.Index < 0 || _state.Index >= _state.Plan.Steps.Length) return ActionKind.None;
            return _state.Plan.Steps[_state.Index];
        }

        private string BuildPlan()
        {
            if (_state.Plan == null || _state.Plan.StepNames == null || _state.Plan.StepNames.Length == 0)
                return string.Empty;
            var builder = new System.Text.StringBuilder();
            for (int i = 0; i < _state.Plan.StepNames.Length; i++)
            {
                if (i > 0) builder.Append(" → ");
                if (i == _state.Index) builder.Append("[");
                builder.Append(_state.Plan.StepNames[i]);
                if (i == _state.Index) builder.Append("]");
            }
            return builder.ToString();
        }
    }
}
