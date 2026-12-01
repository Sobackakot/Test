using System.Collections.Generic;
using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Contracts.Goal;
using Lucky38.Survival.Contracts.Plan;
using Lucky38.Survival.Domain.Action;
using Lucky38.Survival.Domain.Goal;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Plan
{
    internal sealed class GoapPlanner
    {
        private readonly StateHasher _hasher;
        private readonly SurvivalHeuristic _heuristic;
        private readonly ActionCatalog _actions;
        private readonly IGoalQuery _goals;
        private readonly WorldPool _worlds;
        private readonly PlanNodePool _nodes;

        public GoapPlanner(StateHasher hasher, SurvivalHeuristic heuristic, ActionCatalog actions, IGoalQuery goals, WorldPool worlds, PlanNodePool nodes)
        {
            _hasher = hasher;
            _heuristic = heuristic;
            _actions = actions;
            _goals = goals;
            _worlds = worlds;
            _nodes = nodes;
        }

        public PlanResult Build(WorldState start, GoalDecision decision, SurvivalBalance balance)
        {
            var result = new PlanResult();
            result.Steps = new ActionKind[0];
            result.StepNames = new string[0];
            if (decision == null || !decision.HasGoal) return result;
            if (_goals.IsSatisfied(start, decision, balance))
            {
                result.Found = true;
                return result;
            }

            var open = new PlanPriorityQueue();
            var closed = new Dictionary<int, float>();
            var rentedNodes = new List<PlanNode>();
            var rentedStates = new List<WorldState>();
            PlanNode root = _nodes.RentNode();
            root.Cost = 0f;
            root.State = _worlds.RentCopy(start);
            root.Action = ActionKind.None;
            root.ActionName = string.Empty;
            rentedNodes.Add(root);
            rentedStates.Add(root.State);
            open.Enqueue(root, 0f);
            IReadOnlyList<IActionLogic> logics = _actions.All;
            int budget = balance.PlannerBudget;
            int spent = 0;
            PlanResult found = null;

            while (open.Count > 0 && spent < budget)
            {
                PlanNode current = open.Dequeue();
                spent++;
                if (_goals.IsSatisfied(current.State, decision, balance))
                {
                    found = BuildPath(current);
                    break;
                }

                int hash = _hasher.Hash(current.State);
                float known;
                if (closed.TryGetValue(hash, out known) && current.Cost >= known) continue;
                closed[hash] = current.Cost;

                for (int i = 0; i < logics.Count; i++)
                {
                    IActionLogic action = logics[i];
                    if (!action.CheckPreconditions(current.State)) continue;
                    WorldState next = _worlds.RentCopy(current.State);
                    action.ApplyEffects(next);
                    float cost = current.Cost + action.Cost;
                    int nextHash = _hasher.Hash(next);
                    float nextKnown;
                    if (closed.TryGetValue(nextHash, out nextKnown) && cost >= nextKnown)
                    {
                        _worlds.Return(next);
                        continue;
                    }
                    PlanNode node = _nodes.RentNode();
                    node.Parent = current;
                    node.Cost = cost;
                    node.State = next;
                    node.Action = action.Kind;
                    node.ActionName = action.Name;
                    rentedNodes.Add(node);
                    rentedStates.Add(next);
                    float total = cost + _heuristic.Estimate(next, decision, balance);
                    open.Enqueue(node, total);
                }
            }

            for (int i = 0; i < rentedStates.Count; i++) _worlds.Return(rentedStates[i]);
            for (int i = 0; i < rentedNodes.Count; i++) _nodes.Return(rentedNodes[i]);
            return found ?? result;
        }

        private PlanResult BuildPath(PlanNode node)
        {
            var kinds = new List<ActionKind>();
            var names = new List<string>();
            PlanNode current = node;
            while (current != null && current.Action != ActionKind.None)
            {
                kinds.Add(current.Action);
                names.Add(current.ActionName);
                current = current.Parent;
            }
            kinds.Reverse();
            names.Reverse();
            return new PlanResult
            {
                Found = true,
                Steps = kinds.ToArray(),
                StepNames = names.ToArray()
            };
        }
    }
}
