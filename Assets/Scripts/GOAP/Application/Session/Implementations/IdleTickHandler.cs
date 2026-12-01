using Lucky38.Survival.Contracts.Action;

namespace Lucky38.Survival.Application.Session
{
    public sealed class IdleTickHandler : ITickHandler
    {
        private readonly PlanAcquisitionService _acquisition;

        public IdleTickHandler(PlanAcquisitionService acquisition)
        {
            _acquisition = acquisition;
        }

        public int Order => 1;

        public bool TryHandle(TickContext context)
        {
            if (context.State.Busy) return false;
            if (_acquisition.TryAcquire(context.Simulation, context.State)) return false;
            context.Simulation.AdvanceClock(context.Delta, ActionKind.None, true);
            return true;
        }
    }
}
