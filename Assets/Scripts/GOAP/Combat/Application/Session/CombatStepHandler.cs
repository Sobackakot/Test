namespace Lucky38.Combat.Application.Session
{
    public sealed class CombatStepHandler : ICombatTickHandler
    {
        public int Order => 1;

        public bool TryHandle(CombatTickContext context)
        {
            if (context == null || context.State == null || context.Simulation == null) return false;
            if (!context.State.HasStep) return false;
            if (context.Simulation.ShouldBreak(context.State.Current))
            {
                context.State.ClearPlan();
                return false;
            }
            if (context.Simulation.CanExecute(context.State.Current))
            {
                context.State.ActionName = context.Simulation.ActionName(context.State.Current);
                if (context.Actuator != null)
                    context.Actuator.Perform(context.State.Current);
                return true;
            }
            context.State.Advance();
            return true;
        }
    }
}
