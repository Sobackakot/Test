

namespace Lucky38.EnemyAI.Presentation.Factory
{
    public interface IFactory 
    {
        IGameResources resources { get; }
        IEntity NewEntity(PoolSystem pool);
    }
}

