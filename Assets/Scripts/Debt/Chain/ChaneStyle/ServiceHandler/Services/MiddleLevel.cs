using UnityEngine;

namespace Lucky38.Debt.Chain
{

public class MiddleLevel : LevelServiceBase
{ 
    public override void Handle(IGameLevel client)
    { 
        if(client.levelType == LevelType.Middle)
        { 
            Debug.Log("Middle Update ");  
            return;
        }
        base.Handle(client);
    }

}
}
