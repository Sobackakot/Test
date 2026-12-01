using System;
using System.Collections.Generic;

namespace Lucky38.Goap.Domain
{

// ���������� ����: �������� ������ ���� ��� (�� �������).
public class BeFedGoal : GOAPGoal
{
    public BeFedGoal(IAgentContext Context) : base(Context)
    {
    }

    public override void SetupGoal()
    {
        priority = 10f; // ������� ��������� ��� ���������

        // ������� ���������: IsHungryFact ������ ���� False.
        AddGoalFact(new IsHungryFact(false));
    }

    // ���������, ���������� �� ����, ��������� ���������� ��������� ����.
    public override bool IsGoalAchieved(Dictionary<Type, GOAPFact> worldState)
    {
        // ������ IsHungryFact �� ��������� (Context.IsCharacterHungry())
        return !Context.IsCharacterHungry();
    }
}
}
