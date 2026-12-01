using UnityEngine;



namespace Lucky38.EnemyAI.Presentation.Factory
{
    public interface ICreator  
    {
        PoolSystem pool { get;}
        void Creating(IFactory factory);
        void CreatingPool(GameObject prefab, EntityType type, int count, Vector3 pos, Quaternion rot);
    }
}