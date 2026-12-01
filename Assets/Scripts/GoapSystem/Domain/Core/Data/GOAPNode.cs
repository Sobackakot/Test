using System;
using System.Collections.Generic;
using System.Linq;

namespace Lucky38.Goap.Domain
{

// GOAPNode: ������������ ���� ������ �������������� ��������� ���� � ����� ������ A*.
public class GOAPNode
{
    // ��������� ���� ������ �������� ��� ������ ������ �������������� ������
     public Dictionary<Type, GOAPFact> WorldState { get; private set; }

    public GOAPNode Parent { get; private set; }
    public GOAPAction Action { get; private set; }
    public float RunningCost { get; private set; }

    // �����������
    public GOAPNode(Dictionary<Type, GOAPFact> parentState, GOAPNode parent, GOAPAction action, float cost)
    {
        // ��������� ��������� �������� (�����! ��������� � ���� �����)
        WorldState = parentState.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.Clone());

        Parent = parent;
        Action = action;
        RunningCost = cost;

        // ���� ���� ��������, ��������� ��� �������
        if (Action != null)
        {
            ApplyEffects(Action.GetEffects());
        }
    }
    public string GetStateKey()
    {
        // ���������� �� ����� ���� �����������, ��� ������� ������ ������ ��������,
        // ��� ���������� ��� ������������������ �����, ���������� �� ������� ���������� ������.
        return string.Join("|",
            WorldState
                .OrderBy(kv => kv.Key.FullName)
                .Select(kv => $"{kv.Key.FullName}:{kv.Value.GetValue()}"));
    }
    // ���������� �������� �������� � ��������� ����
    private void ApplyEffects(Dictionary<Type, GOAPFact> effects)
    {
        foreach (var kvp in effects)
        {
            // ���������� Type ��� ���� ��� ����������/������
            WorldState[kvp.Key] = kvp.Value.Clone();
        }
    }
}
}
