
namespace Lucky38.EnemyAI.Presentation.BehaviourTree
{
    // DoNothingNode ����������� �� NodeBase
    public class DoNothingNode : NodeBase
    {
        // ����� Evaluate() � ��� ������������ ������ � ���� ����
        public override Status Evaluate()
        {
            // �� ������ ���������� Status.Success
            return Status.Success;
        }
    }
}