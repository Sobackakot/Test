using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Contracts.Inventory;
using Lucky38.Survival.Domain.Condition;
using Lucky38.Survival.Domain.Inventory;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Action
{
    internal abstract class SurvivalActionBase : IActionLogic
    {
        public abstract ActionKind Kind { get; }
        public abstract string Name { get; }
        public abstract float Cost { get; }
        public abstract float BaseDuration { get; }
        public virtual float BaseFailChance => 0.05f;
        public virtual ItemKind[] RequiredTools => new ItemKind[0];
        protected IWorldCondition Preconditions { get; set; }

        public bool CheckPreconditions(WorldState state)
        {
            return state != null && Preconditions != null && Preconditions.IsMet(state);
        }

        public abstract void ApplyEffects(WorldState state);

        public virtual float ResolveQuality(WorldState state)
        {
            ItemKind[] tools = RequiredTools;
            if (state == null || state.Inventory == null || tools == null || tools.Length == 0) return 100f;
            ItemModel tool = state.Inventory.GetBest(tools);
            return tool != null ? tool.Quality : 100f;
        }

        protected float ClampVital(float value)
        {
            if (value < 0f) return 0f;
            if (value > 100f) return 100f;
            return value;
        }
    }
}
