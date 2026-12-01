using System.Collections.Generic;

namespace Lucky38.EnemyAI.Contracts.Config
{
    public interface IGameResources
    {
        Dictionary<EntityType, IEntityConfig> entities { get; }
        IEntityConfig GetEntityConfig(EntityType type); 
    } 
}
