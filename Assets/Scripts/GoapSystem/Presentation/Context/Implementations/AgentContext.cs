using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Lucky38.Goap.Presentation
{

public class AgentContext : MonoBehaviour, IAgentContext
{
    // --- ����������� ---
    public float CurrentHunger = 50f; // ������� ������
    public float CurrentEnergy = 100f; // ����� �������

    // --- �������/��������� (����� �������������� GOAP-�������) ---
    public bool HasRawFood = false; // ������� ����� ���
    public bool HasAxeTool = false; // ������� ������
    public bool HasWood = false; // ������� ����
    public bool IsFireLit = false; // ����� �� ������

    // ����� ��� �����������, ������� �� �������� (������ "�������" ��� GOAP)
    public bool IsCharacterHungry()
    {
        return CurrentHunger < 20f;
    }

    public float Now => Time.time;

    float IAgentContext.CurrentHunger { get => CurrentHunger; set => CurrentHunger = value; }
    float IAgentContext.CurrentEnergy { get => CurrentEnergy; set => CurrentEnergy = value; }
    bool IAgentContext.HasRawFood { get => HasRawFood; set => HasRawFood = value; }
    bool IAgentContext.HasAxeTool { get => HasAxeTool; set => HasAxeTool = value; }
    bool IAgentContext.HasWood { get => HasWood; set => HasWood = value; }
    bool IAgentContext.IsFireLit { get => IsFireLit; set => IsFireLit = value; }

    private void Update()
    {
        // �������� ������� �������� (���� � ����������� ������)
        CurrentEnergy -= Time.deltaTime * 0.5f;
        CurrentHunger -= Time.deltaTime * 0.1f;
        CurrentEnergy = Mathf.Clamp(CurrentEnergy, 0f, 100f);
        CurrentHunger = Mathf.Clamp(CurrentHunger, 0f, 100f);

        if (IsCharacterHungry())
        {
            Debug.LogWarning($"[Context]: �������� �������! Hunger: {CurrentHunger:F1}");
        }
    }
}
}
