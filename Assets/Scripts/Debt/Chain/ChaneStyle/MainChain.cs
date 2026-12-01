using UnityEngine;

namespace Lucky38.Debt.Chain
{

public class MainChain : MonoBehaviour
{ 
    private ILevelService lvlService;
    private IGameLevel gameLevel;

    public LevelType levelType = LevelType.None;
     
    void Start()
    {  
        gameLevel = new GameLevel(LevelType.Middle);
        
        lvlService = new SimpleLevel();

        lvlService.SetNext(new HardcoreLevel())

            .SetNext(new MiddleLevel()); 
    }
     
    void Update()
    {
        gameLevel.SetGameLevel(levelType);
        lvlService.Handle(gameLevel);
    }
}
}
