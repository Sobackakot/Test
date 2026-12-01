using Lucky38.Survival.Contracts.World;

namespace Lucky38.Survival.Domain.World
{
    internal sealed class WorldSnapshotWriter
    {
        public SurvivalSessionSnapshot Write(WorldState state, SurvivalBalance balance, int sequence)
        {
            var snapshot = new SurvivalSessionSnapshot();
            if (state == null)
            {
                snapshot.Items = new Contracts.Inventory.ItemSnapshot[0];
                return snapshot;
            }
            snapshot.SequenceNumber = sequence;
            snapshot.Hunger = state.Hunger;
            snapshot.Thirst = state.Thirst;
            snapshot.Energy = state.Energy;
            snapshot.RawFood = state.RawFood;
            snapshot.CookedFood = state.CookedFood;
            snapshot.FoodReserve = state.FoodReserve;
            snapshot.Wood = state.Wood;
            snapshot.Water = state.Water;
            snapshot.FireFuel = state.FireFuel;
            snapshot.Items = state.Inventory != null ? state.Inventory.ToSnapshots() : new Contracts.Inventory.ItemSnapshot[0];
            float collapseHunger = balance != null ? balance.CollapseHunger : 95f;
            float collapseThirst = balance != null ? balance.CollapseThirst : 95f;
            snapshot.IsExhausted = state.Energy <= 0f && (state.Hunger >= collapseHunger || state.Thirst >= collapseThirst);
            return snapshot;
        }
    }
}
