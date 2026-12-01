using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Contracts.Inventory;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Action
{
    internal sealed class LightFireAction : SurvivalActionBase
    {
        public override ActionKind Kind => ActionKind.LightFire;
        public override string Name => "Разжечь костёр";
        public override float Cost => 1f;
        public override float BaseDuration => 3f;
        public override float BaseFailChance => 0.12f;
        public override ItemKind[] RequiredTools => new[] { ItemKind.FireStarter };

        public LightFireAction(Condition.WorldConditionFactory conditions)
        {
            Preconditions = conditions.All(
                conditions.Not(conditions.FireLit()),
                conditions.Any(
                    conditions.All(conditions.HasItem(ItemKind.FireStarter), conditions.WoodAtLeast(1)),
                    conditions.WoodAtLeast(2)));
        }

        public override void ApplyEffects(WorldState state)
        {
            if (state.Inventory.Has(ItemKind.FireStarter)) state.Wood -= 1;
            else state.Wood -= 2;
            state.FireFuel = 45f;
        }

        public override float ResolveQuality(WorldState state)
        {
            if (state != null && state.Inventory != null && state.Inventory.Has(ItemKind.FireStarter))
                return base.ResolveQuality(state);
            return 35f;
        }
    }
}
