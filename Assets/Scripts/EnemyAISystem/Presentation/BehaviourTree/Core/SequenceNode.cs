namespace Lucky38.EnemyAI.Presentation.BehaviourTree
{
    public class SequenceNode : CompositeNode
    {
        public SequenceNode(params NodeBase[] nodes) : base(nodes) { }

        public override Status Evaluate()
        {
            foreach (var child in children)
            {
                switch (child.Evaluate())
                {
                    case Status.Failure:
                        return Status.Failure;
                    case Status.Success:
                        continue;
                    case Status.Running:
                        return Status.Running;
                }
            }
            return Status.Success;
        }
    }
}