using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Rule
{
    internal sealed class EnergyCrossedMessageRule : IClockMessageRule
    {
        public string TryMessage(WorldState state, ClockContext context)
        {
            if (context.EnergyWasFine && state.Energy < context.Balance.RestEnergyThreshold)
                return "Силы на исходе";
            return null;
        }
    }
}
