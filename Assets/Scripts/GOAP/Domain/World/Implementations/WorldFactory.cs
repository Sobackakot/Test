using Lucky38.Survival.Contracts.Inventory;
using Lucky38.Survival.Domain.Inventory;

namespace Lucky38.Survival.Domain.World
{
    internal sealed class WorldFactory
    {
        private readonly ItemPool _items;

        public WorldFactory(ItemPool items)
        {
            _items = items;
        }

        public void Fill(WorldState state, SurvivalBalance balance)
        {
            state.Hunger = balance.InitialHunger;
            state.Thirst = balance.InitialThirst;
            state.Energy = balance.InitialEnergy;
            state.RawFood = balance.InitialRawFood;
            state.CookedFood = balance.InitialCookedFood;
            state.FoodReserve = balance.InitialFoodReserve;
            state.Wood = balance.InitialWood;
            state.Water = balance.InitialWater;
            state.FireFuel = balance.InitialFireFuel;
            state.Inventory.ReleaseAll();
            if (balance.StartWithAxe)
                state.Inventory.Add(_items.RentNew(ItemKind.FoundAxe, balance.FoundAxeQuality, 100f));
            if (balance.StartWithCrossbow)
                state.Inventory.Add(_items.RentNew(ItemKind.Crossbow, balance.CrossbowQuality, 100f));
            if (balance.StartWithCookware)
                state.Inventory.Add(_items.RentNew(ItemKind.Cookware, balance.CookwareQuality, 100f));
            if (balance.StartWithFireStarter)
                state.Inventory.Add(_items.RentNew(ItemKind.FireStarter, balance.FireStarterQuality, 100f));
            for (int i = 0; i < balance.InitialBolts; i++)
                state.Inventory.Add(_items.RentNew(ItemKind.Bolt, 100f, 100f));
        }
    }
}
