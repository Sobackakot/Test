using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Lucky38.Debt.Chain
{
    public interface IGameLevel
    {
        LevelType levelType { get;}
        void SetGameLevel(LevelType levelType);
    }
    public enum LevelType
    {
       Simple,
       Middle,
       Hardcore,
       None
    }
}

