using Lucky38.Survival.Domain.Inventory;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Rule
{
    internal sealed class ToolWearClockRule : IClockRule
    {
        public void Apply(WorldState state, ClockContext context)
        {
            if (context.Idle || context.Action == null) return;
            if (context.Action.RequiredTools == null || context.Action.RequiredTools.Length == 0) return;
            ItemModel tool = state.Inventory.GetBest(context.Action.RequiredTools);
            if (tool == null) return;
            tool.Durability -= context.Balance.ToolWearPerSecond * context.Delta;
            if (tool.IsBroken) state.Inventory.RemoveBroken();
        }
    }
}
