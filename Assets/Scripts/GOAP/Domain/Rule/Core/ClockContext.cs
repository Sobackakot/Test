using Lucky38.Survival.Domain.Action;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Rule
{
    internal sealed class ClockContext
    {
        public float Delta;
        public bool Idle;
        public IActionLogic Action;
        public SurvivalBalance Balance;
        public bool HungerWasFine;
        public bool ThirstWasFine;
        public bool EnergyWasFine;
        public bool FireWasLit;
        public int ItemsBefore;
    }
}
