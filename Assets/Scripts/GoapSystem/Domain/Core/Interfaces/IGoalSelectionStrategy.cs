using System.Collections.Generic;
using System;

namespace Lucky38.Goap.Domain
{

// IGoalSelectionStrategy: ��������� ��� �������� �����������.
public interface IGoalSelectionStrategy
{
    // ����� ��������� ��� ���� � ������� ��������� ����, ���������� ������.
    GOAPGoal SelectBestGoal(List<GOAPGoal> allGoals, Dictionary<Type, GOAPFact> worldState);
}
}
