using System.Collections.Generic;

namespace Lucky38.Survival.Domain.Plan
{
    internal sealed class PlanPriorityQueue
    {
        private readonly List<PlanNode> _nodes = new List<PlanNode>();
        private readonly List<float> _priorities = new List<float>();

        public int Count => _nodes.Count;

        public void Enqueue(PlanNode node, float priority)
        {
            _nodes.Add(node);
            _priorities.Add(priority);
            SiftUp(_nodes.Count - 1);
        }

        public PlanNode Dequeue()
        {
            PlanNode best = _nodes[0];
            int last = _nodes.Count - 1;
            _nodes[0] = _nodes[last];
            _priorities[0] = _priorities[last];
            _nodes.RemoveAt(last);
            _priorities.RemoveAt(last);
            if (_nodes.Count > 0) SiftDown(0);
            return best;
        }

        private void SiftUp(int index)
        {
            while (index > 0)
            {
                int parent = (index - 1) / 2;
                if (_priorities[index] >= _priorities[parent]) break;
                Swap(index, parent);
                index = parent;
            }
        }

        private void SiftDown(int index)
        {
            while (true)
            {
                int left = index * 2 + 1;
                int right = left + 1;
                int smallest = index;
                if (left < _nodes.Count && _priorities[left] < _priorities[smallest]) smallest = left;
                if (right < _nodes.Count && _priorities[right] < _priorities[smallest]) smallest = right;
                if (smallest == index) break;
                Swap(index, smallest);
                index = smallest;
            }
        }

        private void Swap(int left, int right)
        {
            PlanNode node = _nodes[left];
            _nodes[left] = _nodes[right];
            _nodes[right] = node;
            float priority = _priorities[left];
            _priorities[left] = _priorities[right];
            _priorities[right] = priority;
        }
    }
}
