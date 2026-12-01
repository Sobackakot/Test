using Lucky38.Survival.Contracts.Action;

namespace Lucky38.Survival.Application.Session
{
    public sealed class ActionProgressTickHandler : ITickHandler
    {
        public int Order => 2;

        public bool TryHandle(TickContext context)
        {
            if (!context.State.Busy) return false;
            ActionKind action = Current(context);
            context.Simulation.AdvanceClock(context.Delta, action, false);
            context.State.Elapsed += context.Delta;
            if (context.State.Elapsed < context.State.Duration) return true;
            var report = context.Simulation.Complete(action);
            context.State.Busy = false;
            context.State.Elapsed = 0f;
            context.State.ActionName = string.Empty;
            context.State.Plan = null;
            context.State.Index = 0;
            if (!report.Succeeded) context.State.ReplanCooldown = 0.35f;
            return true;
        }

        private ActionKind Current(TickContext context)
        {
            var state = context.State;
            if (state.Plan == null || state.Plan.Steps == null) return ActionKind.None;
            if (state.Index < 0 || state.Index >= state.Plan.Steps.Length) return ActionKind.None;
            return state.Plan.Steps[state.Index];
        }
    }
}
