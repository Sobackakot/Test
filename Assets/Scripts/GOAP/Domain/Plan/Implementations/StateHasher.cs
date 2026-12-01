using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Plan
{
    internal sealed class StateHasher
    {
        public int Hash(WorldState state)
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 31 + (int)state.Hunger;
                hash = hash * 31 + (int)state.Thirst;
                hash = hash * 31 + (int)state.Energy;
                hash = hash * 31 + state.RawFood;
                hash = hash * 31 + state.CookedFood;
                hash = hash * 31 + state.FoodReserve;
                hash = hash * 31 + state.Wood;
                hash = hash * 31 + state.Water;
                hash = hash * 31 + (state.FireFuel > 0f ? 1 : 0);
                hash = hash * 31 + state.Inventory.Signature();
                return hash;
            }
        }
    }
}
