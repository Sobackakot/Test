
namespace Lucky38.Goap.Domain
{

public class GOAPChopWoodAction : GOAPAction
{
    public GOAPChopWoodAction(IAgentContext Context) : base(Context)
    {
    }
    private float chopDuration = 2.0f; // �����, ����������� ��� �����
    private float startTime = 0f;

  

    public override void SetupAction()
    {
        // �����������: ����� ������ ����� ����� (HasAxeTool).
        AddPrecondition(new HasAxeFact(true));

        // ������: ����� �������� ����� (HasWood).
        AddEffect(new HasWoodFact(true));

        cost = 3.0f; // ����� ������� ������ �������, ��� ���
    }

    public override bool CheckProceduralPrecondition()
    {
        // ��������: ��������� �� ����� ����� � ������� ��� � ���� ������.
        // ��� ����������� �������: ������ true, ���� ���� �����.
        return Context.HasAxeTool;
    }

    public override bool Perform()
    {
        if (!isRunning)
        {
            isRunning = true;
            startTime = Context.Now;
        }

        // --- ������ ���������� ---
        if (Context.Now - startTime >= chopDuration)
        {
            // �����: �������� �������� ����
            Context.HasWood = true;
            Context.CurrentEnergy -= cost * 10f; // ������ ����� �������
            return true; // �������� ���������
        }

        return false; // �������� ������������
    }

    public override bool IsActionFinished()
    {
        // ���������� ����������� ������ Perform
        return !isRunning && Context.HasWood;
    }

    public override void Reset()
    {
        isRunning = false;
        startTime = 0f;
    }
}
}
