using Lucky38.Survival.Contracts.Config;
using UnityEngine;

namespace Lucky38.Survival.Infrastructure.Config
{
    [CreateAssetMenu(fileName = "SurvivalBalance", menuName = "Survival/Balance")]
    public sealed class SurvivalBalanceConfig : ScriptableObject
    {
        public int RandomSeed = 1;
        public float InitialHunger = 80f;
        public float InitialThirst = 10f;
        public float InitialEnergy = 100f;
        public int InitialRawFood;
        public int InitialCookedFood;
        public int InitialFoodReserve;
        public int InitialWood;
        public int InitialWater;
        public float InitialFireFuel;
        public int InitialBolts = 4;
        public bool StartWithAxe = true;
        public bool StartWithCrossbow = true;
        public bool StartWithCookware = true;
        public bool StartWithFireStarter = true;
        public float FoundAxeQuality = 85f;
        public float CrossbowQuality = 70f;
        public float CookwareQuality = 100f;
        public float FireStarterQuality = 100f;
        public float EatHungerThreshold = 20f;
        public float DrinkThirstThreshold = 40f;
        public float RestEnergyThreshold = 45f;
        public float CollapseHunger = 95f;
        public float CollapseThirst = 95f;
        public int StockpileTarget = 12;
        public int StockpileBatch = 4;
        public float EnergyDrainPerSecond = 1f;
        public float IdleEnergyDrainPerSecond = 0.15f;
        public float HungerDrainPerSecond = 0.5f;
        public float HungerIdleMultiplier = 2f;
        public float ThirstDrainPerSecond = 0.35f;
        public float ThirstIdlePerSecond = 0.2f;
        public float ToolWearPerSecond = 1f;
        public float FireDrainPerSecond = 1f;
        public float ReserveEnergyRestore = 100f;
        public float FailureEnergyLoss = 10f;
        public int PlannerBudget = 4000;

        public SurvivalBalanceSnapshot ToSnapshot()
        {
            return new SurvivalBalanceSnapshot
            {
                RandomSeed = RandomSeed,
                InitialHunger = InitialHunger,
                InitialThirst = InitialThirst,
                InitialEnergy = InitialEnergy,
                InitialRawFood = InitialRawFood,
                InitialCookedFood = InitialCookedFood,
                InitialFoodReserve = InitialFoodReserve,
                InitialWood = InitialWood,
                InitialWater = InitialWater,
                InitialFireFuel = InitialFireFuel,
                InitialBolts = InitialBolts,
                StartWithAxe = StartWithAxe,
                StartWithCrossbow = StartWithCrossbow,
                StartWithCookware = StartWithCookware,
                StartWithFireStarter = StartWithFireStarter,
                FoundAxeQuality = FoundAxeQuality,
                CrossbowQuality = CrossbowQuality,
                CookwareQuality = CookwareQuality,
                FireStarterQuality = FireStarterQuality,
                EatHungerThreshold = EatHungerThreshold,
                DrinkThirstThreshold = DrinkThirstThreshold,
                RestEnergyThreshold = RestEnergyThreshold,
                CollapseHunger = CollapseHunger,
                CollapseThirst = CollapseThirst,
                StockpileTarget = StockpileTarget,
                StockpileBatch = StockpileBatch,
                EnergyDrainPerSecond = EnergyDrainPerSecond,
                IdleEnergyDrainPerSecond = IdleEnergyDrainPerSecond,
                HungerDrainPerSecond = HungerDrainPerSecond,
                HungerIdleMultiplier = HungerIdleMultiplier,
                ThirstDrainPerSecond = ThirstDrainPerSecond,
                ThirstIdlePerSecond = ThirstIdlePerSecond,
                ToolWearPerSecond = ToolWearPerSecond,
                FireDrainPerSecond = FireDrainPerSecond,
                ReserveEnergyRestore = ReserveEnergyRestore,
                FailureEnergyLoss = FailureEnergyLoss,
                PlannerBudget = PlannerBudget
            };
        }
    }
}
