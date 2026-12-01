using System.Collections.Generic;
using System.Linq;
using System;

namespace Lucky38.Goap.Domain
{

// HighestPriorityStrategy: ��������� ����������� ����� �� ���������� ����������.
public class HighestPriorityStrategy : IGoalSelectionStrategy
{
    public GOAPGoal SelectBestGoal(List<GOAPGoal> allGoals, Dictionary<Type, GOAPFact> worldState)
    {
        GOAPGoal bestGoal = null;
        float highestPriority = 0f;

        foreach (GOAPGoal goal in allGoals)
        {
            // ������� ���������, ���������� �� ����
            if (goal.IsGoalAchieved(worldState))
            {
                continue;
            }

            // ����� �������� ����� ������������
            if (goal.priority > highestPriority)
            {
                highestPriority = goal.priority;
                bestGoal = goal;
            }
        }

        return bestGoal;
    }
}
}
