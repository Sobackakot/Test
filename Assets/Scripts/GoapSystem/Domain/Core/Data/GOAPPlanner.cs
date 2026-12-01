// GOAPPlanner: ������ �������� �� �������� GOAPFact
using System;
using System.Collections.Generic;
using System.Linq;

namespace Lucky38.Goap.Domain
{

public sealed class GOAPPlanner
{
    public Queue<GOAPAction> Plan(
         Dictionary<Type, GOAPFact> worldState,
         Dictionary<Type, GOAPFact> goalState,
         List<GOAPAction> availableActions
         )
    {
        // --- ������������� ������ A* ---

        // OPEN list: ������ ����� ��� ������������
        List<GOAPNode> openList = new List<GOAPNode>();

        // **�����:** CLOSED list / �����������: ������� ��� ������������ ���������� ���������
        // ����: ���������� ��������� ���� ��������� ���� (StateKey). ��������: ����������� ����������� Cost.
        Dictionary<string, float> bestCosts = new Dictionary<string, float>();

        GOAPNode startNode = new GOAPNode(worldState, null, null, 0);
        openList.Add(startNode);

        bestCosts[startNode.GetStateKey()] = 0f; // ��������� ��������� ������ ����� 0

        // --- ����� ���� (A* Algorithm) ---

        while (openList.Count > 0)
        {
            // ������� ���� � ���������� G-Cost (RunningCost)
            GOAPNode currentNode = openList.OrderBy(n => n.RunningCost).First();

            // ������� ��� �� OPEN
            openList.Remove(currentNode);

            string currentStateKey = currentNode.GetStateKey();

            // �������: ���� �� ����� ��� �� ��������� ���� (�� �����) � ������ (�������) ����������
            // � �������� ���������� ��������, ���������� ���� ����.
            if (bestCosts.TryGetValue(currentStateKey, out float knownCost) && knownCost < currentNode.RunningCost)
            {
                continue;
            }

            // --- 1. �������� ���� ---
            if (CheckGoalMet(goalState, currentNode.WorldState))
            {
                return ReconstructPlan(currentNode);
            }

            // --- 2. ���������� (Expansion) ---
            List<GOAPAction> validActions = FindValidActions(currentNode.WorldState, availableActions);

            foreach (GOAPAction action in validActions)
            {
                // ��������� ������� ��������, ����� �������� ����� ��������� ����
                Dictionary<Type, GOAPFact> nextWorldState = ApplyEffects(currentNode.WorldState, action.GetEffects());

                float newCost = currentNode.RunningCost + action.cost;
                GOAPNode newNode = new GOAPNode(nextWorldState, currentNode, action, newCost);
                string newStateKey = newNode.GetStateKey();

                // ��������: ���� ����� ��������� ��� ���� � ��� ��������� ��������� ����� (������), �� ����������.
                if (bestCosts.TryGetValue(newStateKey, out float c) && c <= newCost)
                {
                    continue;
                }

                // ��� ������ ��� ������ ���, ����� �� ����� ��� ���������. ���������/���������.
                bestCosts[newStateKey] = newCost;
                openList.Add(newNode);
            }
        }
        return null;
    }
    // --- ����� ��������������� ����� ---
    // ��������� ������� � ����� WorldState (��� ��������� ���� ������������).
    private Dictionary<Type, GOAPFact> ApplyEffects(
        Dictionary<Type, GOAPFact> currentState,
        Dictionary<Type, GOAPFact> effects)
    {
        // �������� ����������� �������� ��������� ��� ���������� ���������
        Dictionary<Type, GOAPFact> nextState = new Dictionary<Type, GOAPFact>(currentState);

        foreach (var kvp in effects)
        {
            // ������ ������ �������������� ��� ��������� ���� � ���������
            nextState[kvp.Key] = kvp.Value.Clone();
        }

        return nextState;
    }
    // --- ��������������� ������� (��������� ��� ������ � List<GOAPFact>) ---

    private bool CheckGoalMet(Dictionary<Type, GOAPFact> goal, Dictionary<Type, GOAPFact> world)
    {
        foreach (var kvp in goal)
        {
            Type requiredType = kvp.Key;
            GOAPFact requiredFact = kvp.Value;

            // ��������, ���� �� ��������� ���� � ������� ��������� ���� (������� O(1) ����� �� Type!)
            if (!world.TryGetValue(requiredType, out GOAPFact worldFact))
            {
                // ���� ���� ���������, �� ��� ���, ���� �� ����������.
                return false;
            }

            // ���������� ������ �������������� IsMatch ��� ��������� ��������
            if (!requiredFact.IsMatch(worldFact))
            {
                return false; // �������� �� ���������
            }
        }
        return true;
    }


    private List<GOAPAction> FindValidActions(Dictionary<Type, GOAPFact> worldState, List<GOAPAction> allActions)
    {
        List<GOAPAction> validActions = new List<GOAPAction>();

        foreach (GOAPAction action in allActions)
        {
            bool canRun = true;
            Dictionary<Type, GOAPFact> actionPreconditions = action.GetPreconditions();

            foreach (var kvp in actionPreconditions)
            {
                Type requiredType = kvp.Key;
                GOAPFact requiredFact = kvp.Value;

                // ���������, ���������� �� ���� � ����
                if (!worldState.TryGetValue(requiredType, out GOAPFact worldFact))
                {
                    canRun = false;
                    break;
                }

                // ���������, ��������� �� ��������
                if (!requiredFact.IsMatch(worldFact))
                {
                    canRun = false;
                    break;
                }
            }

            // ��������� CheckProceduralPrecondition ��� ����������
            if (canRun && action.CheckProceduralPrecondition())
            {
                validActions.Add(action);
            }
        }

        return validActions;
    }


    // �������������� ����� (���� �� ���� � ������ � �����������)
    private Queue<GOAPAction> ReconstructPlan(GOAPNode goalNode)
    {
        List<GOAPAction> planList = new List<GOAPAction>();
        GOAPNode currentNode = goalNode;

        while (currentNode.Action != null)
        {
            planList.Add(currentNode.Action);
            currentNode = currentNode.Parent;
        }

        // ����������� ������, ����� �������� ���������� �������
        planList.Reverse();
        return new Queue<GOAPAction>(planList);
    }

}
}
