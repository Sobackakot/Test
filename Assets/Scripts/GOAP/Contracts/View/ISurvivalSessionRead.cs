using Lucky38.Survival.Contracts.World;

namespace Lucky38.Survival.Contracts.View
{
    public interface ISurvivalSessionRead
    {
        SurvivalSessionSnapshot Capture();
    }
}
