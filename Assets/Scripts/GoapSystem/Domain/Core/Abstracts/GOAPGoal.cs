using System.Collections.Generic;
using System.Linq;
using System;

namespace Lucky38.Goap.Domain
{

// GOAPGoal: �����, ����������� �������� �������� ��������� ����.
public abstract class GOAPGoal 
{
    public GOAPGoal(IAgentContext Context)
    {
        this.Context = Context;
    }
    public float priority = 1.0f;
    protected List<GOAPFact> factListGoalState = new List<GOAPFact>();

    protected IAgentContext Context;

    protected virtual void Initializable()
    { 
        SetupGoal();
    } 
    // ����� ��� ��������� ����� (������������ ��� Debug.Log)
    public string GetGoalName()
    {
        return GetType().Name;
    }

    // 1. SetupGoal (��������)
    public abstract void SetupGoal();

    // 2. IsGoalAchieved (��������)
    public abstract bool IsGoalAchieved(Dictionary<Type, GOAPFact> worldState);

    public Dictionary<Type, GOAPFact> GetGoalState()
    {
        return factListGoalState.ToDictionary(f => f.GetType(), f => f);
    }

    protected void AddGoalFact(GOAPFact fact) => factListGoalState.Add(fact);
}
}
