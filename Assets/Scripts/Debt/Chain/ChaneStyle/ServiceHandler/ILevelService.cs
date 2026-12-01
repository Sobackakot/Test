
namespace Lucky38.Debt.Chain
{
    public interface ILevelService
    {
        ILevelService SetNext(ILevelService handler);
        void Handle(IGameLevel difficultyLevel);
    }
}

