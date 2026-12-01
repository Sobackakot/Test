
namespace Lucky38.Goap.Domain
{

// ��������: ������� �����
public class GOAPLightFireAction : GOAPAction
{ 
    public GOAPLightFireAction(IAgentContext Context) : base(Context)
    {
    }
    private float lightDuration = 1.5f;
    private float startTime = 0f;
    public override void SetupAction()
    {
        // �����������: ������ ���� �����.
        AddPrecondition(new HasWoodFact(true));
        // �����������: ����� �� ������ ������.
        AddPrecondition(new IsFireLitFact(false));

        // ������: ����� �����. ����� ���������.
        AddEffect(new IsFireLitFact(true));
        AddEffect(new HasWoodFact(false)); // ����� ���������

        cost = 1.5f;
    }

    public override bool CheckProceduralPrecondition()
    {
        // ��������: ��������� �� ����� � ����� ��� ������ � ���� �� ������/���������.
        // ��� ����������� �������: true, ���� ����� ���� � ������ �� �����.
        return Context.HasWood && !Context.IsFireLit;
    }

    public override bool Perform()
    {
        if (!isRunning)
        {
            isRunning = true;
            startTime = Context.Now;
        }

        // --- ������ ���������� ---
        if (Context.Now - startTime >= lightDuration)
        {
            // �����: �������� �������� ����
            Context.IsFireLit = true;
            Context.HasWood = false; // ����� �������
            Context.CurrentEnergy -= cost * 5f; // ��������� ����� �������
            return true; // �������� ���������
        }

        return false; // �������� ������������
    }

    public override bool IsActionFinished()
    {
        // ���������� ����������� ������ Perform
        return !isRunning && Context.IsFireLit;
    }

    public override void Reset()
    {
        isRunning = false;
        startTime = 0f;
    }
}
}
