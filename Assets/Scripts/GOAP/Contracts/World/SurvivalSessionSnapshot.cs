using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Contracts.Goal;
using Lucky38.Survival.Contracts.Inventory;

namespace Lucky38.Survival.Contracts.World
{
    public sealed class SurvivalSessionSnapshot
    {
        public int SequenceNumber;
        public float Hunger;
        public float Thirst;
        public float Energy;
        public int RawFood;
        public int CookedFood;
        public int FoodReserve;
        public int Wood;
        public int Water;
        public float FireFuel;
        public bool IsExhausted;
        public bool IsRunning;
        public GoalKind Goal;
        public string GoalName;
        public ActionKind Action;
        public string ActionName;
        public string PlanText;
        public string LogText;
        public ItemSnapshot[] Items;
    }
}
