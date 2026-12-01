using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System;
using Zenject;

namespace Lucky38.Goap.Application
{

// GOAPAgent: ����������� �����.
public class GOAPAgent  
{ 
    public  GOAPAgent(
       List<GOAPAction> actions,
       List<GOAPGoal> goals,
       List<WorldFactSensor> sensors,
       IAgentContext context,
       IGoalSelectionStrategy goalSelector)
    {
        availableActions = actions;
        availableGoals = goals;
        _goalSelector = goalSelector;
        // **���������:** ������������� ���� ��������
        // �������� ��� ���������� WorldFactSensor, ������������� � ������ ��� ��� �������� ��������.
        allSensors = sensors;

        // ������������� ��������� � �����
        if (Context == null) Context = context;
        currentPlan = new Queue<GOAPAction>();

        // ��������, ��� ������� �������, ����� GatherWorldState() �� ����� ��������.
        if (allSensors == null || allSensors.Count == 0)
        {
            Debug.LogError("GOAPAgent: �� ������� �� ������ WorldFactSensor! ���� ��������� ���� ����������.");
        }
    }
    // --- ������ �� ������� --- 
    public IAgentContext Context;

    // --- ���������� ������ ---
    private Queue<GOAPAction> currentPlan;
    private GOAPAction currentAction;

    // ��� ��������� �������� � ����
    private List<GOAPAction> availableActions;
    private List<GOAPGoal> availableGoals;

    // ������� ��������� ���� ��� �������
    private Dictionary<Type, GOAPFact> currentWorldState;
    private List<WorldFactSensor> allSensors;

    // --- ��������� ��� ������� --- 
    public string currentGoalName = "None";
    public string currentActionName = "None";

  

    private IGoalSelectionStrategy _goalSelector;
    private readonly GoapViewModel _viewModel = new GoapViewModel();
    public IGoapViewModel ViewModel => _viewModel;
    

    public void Tick()
    {
        // 1. �������� ������������� ������ �����
        if (currentPlan.Count == 0 || (currentAction != null && currentAction.IsActionFinished()))
        {
            if (currentAction != null)
            {
                currentAction.Reset();
                currentAction = null;
            }

            FindBestPlanAndExecute();
        }

        // 2. ���������� �����
        if (currentPlan.Count > 0)
        {
            ExecutePlan();
        }

        // ���������� ���������� �����
        currentActionName = currentAction != null ? currentAction.GetActionName() : "Idle/Planning...";
        _viewModel.SetAction(currentActionName);
    }

    // --- ������ ������������ ---

    private void FindBestPlanAndExecute()
    {
        // 1. �������� ���������� WorldState
        currentWorldState = GatherWorldState();

        // 2. �������� ������ ����
        GOAPGoal bestGoal = SelectBestGoal(currentWorldState);

        if (bestGoal == null)
        {
            currentGoalName = "None (All goals achieved)";
            _viewModel.SetGoal(currentGoalName);
            return;
        }

        currentGoalName = bestGoal.GetGoalName();
        _viewModel.SetGoal(currentGoalName);

        // 3. �������� �����������!
        Debug.Log($"[GOAPAgent]: ������� ����: {currentGoalName}. ���� ����...");

        // ����� ���������� ����� A*
        Queue<GOAPAction> plan = new GOAPPlanner().Plan(
            currentWorldState,
            bestGoal.GetGoalState(),
            availableActions
        );

        if (plan != null && plan.Count > 0)
        {
            currentPlan = plan;
            Debug.Log($"[GOAPAgent]: ���� ������! ��������: {currentPlan.Count}");
        }
        else
        {
            Debug.LogWarning($"[GOAPAgent]: ���������� ��������� ���� ��� ���� {currentGoalName}.");
        }
    }

    private GOAPGoal SelectBestGoal(Dictionary<Type, GOAPFact> worldState)
    {
        // ���� ��������� �� �������, ���������� null, ����� �������� ������
        if (_goalSelector == null) return null;

        // ��� ������� ������ �������� � ���������, ����� ���������� �����!
        return _goalSelector.SelectBestGoal(availableGoals, worldState);
    }

    private Dictionary<Type, GOAPFact> GatherWorldState()
    {
        var worldState = new Dictionary<Type, GOAPFact>();

        // ������ ���������� ��� ������� � ��������� �����, ���� ��� �� null.
        foreach (var sensor in allSensors)
        {
            GOAPFact sensedFact = sensor.SenseFact();

            if (sensedFact != null)
            {
                // ���������� ������� ���������
                worldState.Add(sensedFact.GetType(), sensedFact);
            }
        }

        return worldState;
    }

    // --- ������ ���������� ---

    private void ExecutePlan()
    {
        // ... (������ ExecutePlan �������� �������)
        if (currentAction == null)
        {
            if (currentPlan.Count > 0)
            {
                currentAction = currentPlan.Dequeue();

                if (!currentAction.CheckProceduralPrecondition())
                {
                    Debug.LogError($"[GOAPAgent]: ������! ����������� ������� ��� {currentAction.GetActionName()} �� ���������. ��������� ����.");
                    currentPlan.Clear();
                    currentAction.Reset();
                    currentAction = null;
                    return;
                }
            }
        }

        if (currentAction != null)
        {
            if (currentAction.Perform())
            {
                currentAction.Reset();
                currentAction = null;
            }
        }
    }
}
}
