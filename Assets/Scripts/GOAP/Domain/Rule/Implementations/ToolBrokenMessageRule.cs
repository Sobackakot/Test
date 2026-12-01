using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Rule
{
    internal sealed class ToolBrokenMessageRule : IClockMessageRule
    {
        public string TryMessage(WorldState state, ClockContext context)
        {
            if (state.Inventory.CountAll < context.ItemsBefore) return "Инструмент сломался";
            return null;
        }
    }
}
