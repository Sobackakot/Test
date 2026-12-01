
using System.Collections.Generic;

namespace Lucky38.EnemyAI.Presentation.BehaviourTree
{
    public abstract class CompositeNode : NodeBase
    {
        protected List<NodeBase> children = new List<NodeBase>();

        public CompositeNode(params NodeBase[] nodes)
        {
            children.AddRange(nodes);
        }
    }

}
