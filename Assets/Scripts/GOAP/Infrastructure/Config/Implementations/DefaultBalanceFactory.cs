using Lucky38.Survival.Contracts.Config;

namespace Lucky38.Survival.Infrastructure.Config
{
    public sealed class DefaultBalanceFactory
    {
        public SurvivalBalanceSnapshot Create()
        {
            return new SurvivalBalanceSnapshot
            {
                RandomSeed = 1,
                InitialHunger = 80f,
                InitialThirst = 10f,
                InitialEnergy = 100f,
                InitialRawFood = 0,
                InitialCookedFood = 0,
                InitialFoodReserve = 0,
                InitialWood = 0,
                InitialWater = 0,
                InitialFireFuel = 0f,
                InitialBolts = 4,
                StartWithAxe = true,
                StartWithCrossbow = true,
                StartWithCookware = true,
                StartWithFireStarter = true,
                FoundAxeQuality = 85f,
                CrossbowQuality = 70f,
                CookwareQuality = 100f,
                FireStarterQuality = 100f,
                EatHungerThreshold = 20f,
                DrinkThirstThreshold = 40f,
                RestEnergyThreshold = 45f,
                CollapseHunger = 95f,
                CollapseThirst = 95f,
                StockpileTarget = 12,
                StockpileBatch = 4,
                EnergyDrainPerSecond = 1f,
                IdleEnergyDrainPerSecond = 0.15f,
                HungerDrainPerSecond = 0.5f,
                HungerIdleMultiplier = 2f,
                ThirstDrainPerSecond = 0.35f,
                ThirstIdlePerSecond = 0.2f,
                ToolWearPerSecond = 1f,
                FireDrainPerSecond = 1f,
                ReserveEnergyRestore = 100f,
                FailureEnergyLoss = 10f,
                PlannerBudget = 4000
            };
        }
    }
}
