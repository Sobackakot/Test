using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Contracts.Inventory;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Action
{
    internal interface IActionLogic
    {
        ActionKind Kind { get; }
        string Name { get; }
        float Cost { get; }
        float BaseDuration { get; }
        float BaseFailChance { get; }
        ItemKind[] RequiredTools { get; }
        bool CheckPreconditions(WorldState state);
        void ApplyEffects(WorldState state);
        float ResolveQuality(WorldState state);
    }
}
