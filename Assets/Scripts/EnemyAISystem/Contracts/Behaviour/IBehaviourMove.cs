 
using UnityEngine;
namespace Lucky38.EnemyAI.Contracts.Behaviour
{ 
    public interface IBehaviourMove: IBehaviourBase
    { 
        void Moving(Vector3 targetMove);
    }
}