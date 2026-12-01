using System;
using System.Collections.Generic;
using System.Linq;

namespace Lucky38.Goap.Domain
{

public abstract class GOAPAction  
{
    public GOAPAction(IAgentContext Context)
    {
        this.Context = Context;
    }
    public float cost = 1.0f;

    // ������ ����� � ������ ������ ��� ������� ��������� � ����������
    protected List<GOAPFact> factListPreconditions = new List<GOAPFact>();
    protected List<GOAPFact> factListEffects = new List<GOAPFact>();

    // --- ������ ---
    protected IAgentContext Context;
    protected bool isRunning = false;

    protected virtual void Initializable()
    { 
        SetupAction();
    }

    // ����� ��� ��������� ����� (������������ ��� Debug.Log)
    public string GetActionName()
    {
        return GetType().Name;
    }

    // 1. SetupAction (��������)
    public abstract void SetupAction();

    // --- ������ ��� GOAP-������������ (��������) ---
    protected void AddPrecondition(GOAPFact fact) => factListPreconditions.Add(fact);
    protected void AddEffect(GOAPFact fact) => factListEffects.Add(fact);
    public Dictionary<Type, GOAPFact> GetPreconditions()
    {
        return factListPreconditions.ToDictionary(f => f.GetType(), f => f);
    }

    // ����������� ������ � �������, ��������� Type � �������� �����.
    public Dictionary<Type, GOAPFact> GetEffects()
    {
        return factListEffects.ToDictionary(f => f.GetType(), f => f);
    }

    // --- ������������ ������ ���������� (��������) ---
    public abstract bool CheckProceduralPrecondition();
    public abstract bool Perform();
    public abstract bool IsActionFinished();
    public abstract void Reset();
}
}
