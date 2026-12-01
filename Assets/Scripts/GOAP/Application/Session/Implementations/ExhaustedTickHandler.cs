namespace Lucky38.Survival.Application.Session
{
    public sealed class ExhaustedTickHandler : ITickHandler
    {
        public int Order => 0;

        public bool TryHandle(TickContext context)
        {
            var world = context.Simulation.CaptureWorld();
            if (!world.IsExhausted) return false;
            if (!context.State.ExhaustedNotified)
            {
                context.Simulation.NotifyExhausted();
                context.State.ExhaustedNotified = true;
            }
            context.State.Running = false;
            context.State.Busy = false;
            context.State.ActionName = string.Empty;
            return true;
        }
    }
}
