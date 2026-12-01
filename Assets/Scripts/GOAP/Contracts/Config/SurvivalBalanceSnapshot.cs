namespace Lucky38.Survival.Contracts.Config
{
    public sealed class SurvivalBalanceSnapshot
    {
        public int RandomSeed;
        public float InitialHunger;
        public float InitialThirst;
        public float InitialEnergy;
        public int InitialRawFood;
        public int InitialCookedFood;
        public int InitialFoodReserve;
        public int InitialWood;
        public int InitialWater;
        public float InitialFireFuel;
        public int InitialBolts;
        public bool StartWithAxe;
        public bool StartWithCrossbow;
        public bool StartWithCookware;
        public bool StartWithFireStarter;
        public float FoundAxeQuality;
        public float CrossbowQuality;
        public float CookwareQuality;
        public float FireStarterQuality;
        public float EatHungerThreshold;
        public float DrinkThirstThreshold;
        public float RestEnergyThreshold;
        public float CollapseHunger;
        public float CollapseThirst;
        public int StockpileTarget;
        public int StockpileBatch;
        public float EnergyDrainPerSecond;
        public float IdleEnergyDrainPerSecond;
        public float HungerDrainPerSecond;
        public float HungerIdleMultiplier;
        public float ThirstDrainPerSecond;
        public float ThirstIdlePerSecond;
        public float ToolWearPerSecond;
        public float FireDrainPerSecond;
        public float ReserveEnergyRestore;
        public float FailureEnergyLoss;
        public int PlannerBudget;
    }
}
