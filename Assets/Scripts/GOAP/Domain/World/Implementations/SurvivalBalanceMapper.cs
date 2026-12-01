using Lucky38.Survival.Contracts.Config;

namespace Lucky38.Survival.Domain.World
{
    internal sealed class SurvivalBalanceMapper
    {
        public SurvivalBalance Map(SurvivalBalanceSnapshot snapshot)
        {
            var balance = new SurvivalBalance();
            if (snapshot == null) return balance;
            balance.RandomSeed = snapshot.RandomSeed;
            balance.InitialHunger = Clamp(snapshot.InitialHunger, 0f, 100f);
            balance.InitialThirst = Clamp(snapshot.InitialThirst, 0f, 100f);
            balance.InitialEnergy = Clamp(snapshot.InitialEnergy, 0f, 100f);
            balance.InitialRawFood = ClampInt(snapshot.InitialRawFood);
            balance.InitialCookedFood = ClampInt(snapshot.InitialCookedFood);
            balance.InitialFoodReserve = ClampInt(snapshot.InitialFoodReserve);
            balance.InitialWood = ClampInt(snapshot.InitialWood);
            balance.InitialWater = ClampInt(snapshot.InitialWater);
            balance.InitialFireFuel = snapshot.InitialFireFuel < 0f ? 0f : snapshot.InitialFireFuel;
            balance.InitialBolts = ClampInt(snapshot.InitialBolts);
            balance.StartWithAxe = snapshot.StartWithAxe;
            balance.StartWithCrossbow = snapshot.StartWithCrossbow;
            balance.StartWithCookware = snapshot.StartWithCookware;
            balance.StartWithFireStarter = snapshot.StartWithFireStarter;
            balance.FoundAxeQuality = Clamp(snapshot.FoundAxeQuality, 1f, 100f);
            balance.CrossbowQuality = Clamp(snapshot.CrossbowQuality, 1f, 100f);
            balance.CookwareQuality = Clamp(snapshot.CookwareQuality, 1f, 100f);
            balance.FireStarterQuality = Clamp(snapshot.FireStarterQuality, 1f, 100f);
            balance.EatHungerThreshold = Clamp(snapshot.EatHungerThreshold, 0f, 100f);
            balance.DrinkThirstThreshold = Clamp(snapshot.DrinkThirstThreshold, 0f, 100f);
            balance.RestEnergyThreshold = Clamp(snapshot.RestEnergyThreshold, 0f, 100f);
            balance.CollapseHunger = Clamp(snapshot.CollapseHunger, 1f, 100f);
            balance.CollapseThirst = Clamp(snapshot.CollapseThirst, 1f, 100f);
            balance.StockpileTarget = snapshot.StockpileTarget < 1 ? 1 : snapshot.StockpileTarget;
            balance.StockpileBatch = snapshot.StockpileBatch < 1 ? 1 : snapshot.StockpileBatch;
            balance.EnergyDrainPerSecond = snapshot.EnergyDrainPerSecond < 0f ? 0f : snapshot.EnergyDrainPerSecond;
            balance.IdleEnergyDrainPerSecond = snapshot.IdleEnergyDrainPerSecond < 0f ? 0f : snapshot.IdleEnergyDrainPerSecond;
            balance.HungerDrainPerSecond = snapshot.HungerDrainPerSecond < 0f ? 0f : snapshot.HungerDrainPerSecond;
            balance.HungerIdleMultiplier = snapshot.HungerIdleMultiplier < 1f ? 1f : snapshot.HungerIdleMultiplier;
            balance.ThirstDrainPerSecond = snapshot.ThirstDrainPerSecond < 0f ? 0f : snapshot.ThirstDrainPerSecond;
            balance.ThirstIdlePerSecond = snapshot.ThirstIdlePerSecond < 0f ? 0f : snapshot.ThirstIdlePerSecond;
            balance.ToolWearPerSecond = snapshot.ToolWearPerSecond < 0f ? 0f : snapshot.ToolWearPerSecond;
            balance.FireDrainPerSecond = snapshot.FireDrainPerSecond < 0f ? 0f : snapshot.FireDrainPerSecond;
            balance.ReserveEnergyRestore = Clamp(snapshot.ReserveEnergyRestore, 0f, 100f);
            balance.FailureEnergyLoss = snapshot.FailureEnergyLoss < 0f ? 0f : snapshot.FailureEnergyLoss;
            balance.PlannerBudget = snapshot.PlannerBudget < 100 ? 100 : snapshot.PlannerBudget;
            return balance;
        }

        private float Clamp(float value, float min, float max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        private int ClampInt(int value)
        {
            return value < 0 ? 0 : value;
        }
    }
}
