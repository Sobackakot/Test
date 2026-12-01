 
using UnityEngine;
namespace Lucky38.EnemyAI.Contracts.Behaviour
{ 
    public interface IBehaviourRotate: IBehaviourBase
    { 
        void Rotating(Quaternion targetRotation); 
    }
}