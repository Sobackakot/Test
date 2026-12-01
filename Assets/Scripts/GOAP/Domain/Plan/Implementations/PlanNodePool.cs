using Lucky38.UnitReact.Pool;
using Zenject;

namespace Lucky38.Survival.Domain.Plan
{
    internal sealed class PlanNodePool : PoolObjectClass<PlanNode>
    {
        private readonly DiContainer _container;

        public PlanNodePool(DiContainer container)
        {
            _container = container;
        }

        public PlanNode RentNode()
        {
            PlanNode node = Rent();
            return node ?? _container.Instantiate<PlanNode>();
        }

        public void Return(PlanNode node)
        {
            if (node == null) return;
            TryRelease(node);
        }
    }
}
