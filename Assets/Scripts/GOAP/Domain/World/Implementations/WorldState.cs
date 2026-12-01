using Lucky38.Survival.Domain.Inventory;

namespace Lucky38.Survival.Domain.World
{
    internal sealed class WorldState
    {
        public float Hunger;
        public float Thirst;
        public float Energy;
        public int RawFood;
        public int CookedFood;
        public int FoodReserve;
        public int Wood;
        public int Water;
        public float FireFuel;
        public int Revision;
        public InventoryModel Inventory = new InventoryModel();

        public void CopyFrom(WorldState other, ItemPool items)
        {
            Hunger = other.Hunger;
            Thirst = other.Thirst;
            Energy = other.Energy;
            RawFood = other.RawFood;
            CookedFood = other.CookedFood;
            FoodReserve = other.FoodReserve;
            Wood = other.Wood;
            Water = other.Water;
            FireFuel = other.FireFuel;
            if (Inventory == null) Inventory = new InventoryModel();
            if (items != null) Inventory.Attach(items);
            Inventory.CopyFrom(other.Inventory);
            Revision++;
        }
    }
}
