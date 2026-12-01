using System.Collections.Generic;
using Lucky38.Combat.Contracts.Action;
using Lucky38.Combat.Contracts.Goal;
using Lucky38.Combat.Contracts.Plan;
using Lucky38.Combat.Domain.Action;
using Lucky38.Combat.Domain.Goal;
using Lucky38.Combat.Domain.World;

namespace Lucky38.Combat.Domain.Plan
{
    internal sealed class CombatPlanner
    {
        private readonly CombatActionCatalog _actions;
        private readonly CombatGoalProcessor _goals;
        private readonly World.CombatStatePool _states;

        public CombatPlanner(CombatActionCatalog actions, CombatGoalProcessor goals, World.CombatStatePool states)
        {
            _actions = actions;
            _goals = goals;
            _states = states;
        }

        public CombatPlanResult Build(CombatState start, CombatGoalDecision decision)
        {
            var result = new CombatPlanResult();
            result.Steps = new CombatActionKind[0];
            result.StepNames = new string[0];
            if (start == null || decision == null || !decision.HasGoal) return result;
            if (_goals.IsAchieved(start, decision))
            {
                result.Found = true;
                return result;
            }

            var open = new List<Node>();
            var best = new Dictionary<int, float>();
            var rented = new List<World.CombatState>();
            World.CombatState root = _states.RentCopy(start);
            rented.Add(root);
            open.Add(new Node { Cost = 0f, State = root, Action = CombatActionKind.None, Name = string.Empty });
            IReadOnlyList<ICombatAction> logics = _actions.All;
            int spent = 0;

            while (open.Count > 0 && spent < 64)
            {
                int pick = 0;
                float pickScore = open[0].Cost + _goals.Estimate(open[0].State, decision);
                for (int i = 1; i < open.Count; i++)
                {
                    float score = open[i].Cost + _goals.Estimate(open[i].State, decision);
                    if (score >= pickScore) continue;
                    pick = i;
                    pickScore = score;
                }

                Node current = open[pick];
                open.RemoveAt(pick);
                spent++;
                if (_goals.IsAchieved(current.State, decision))
                {
                    CombatPlanResult found = BuildPath(current);
                    Release(rented);
                    return found;
                }

                int hash = current.State.Signature();
                float known;
                if (best.TryGetValue(hash, out known) && current.Cost >= known) continue;
                best[hash] = current.Cost;

                for (int i = 0; i < logics.Count; i++)
                {
                    ICombatAction action = logics[i];
                    if (!action.CanExecute(current.State)) continue;
                    CombatState next = _states.RentCopy(current.State);
                    rented.Add(next);
                    action.ApplyEffects(next);
                    float cost = current.Cost + action.Cost;
                    int nextHash = next.Signature();
                    float nextKnown;
                    if (best.TryGetValue(nextHash, out nextKnown) && cost >= nextKnown) continue;
                    open.Add(new Node
                    {
                        Parent = current,
                        Cost = cost,
                        State = next,
                        Action = action.Kind,
                        Name = action.Name
                    });
                }
            }

            Release(rented);
            return result;
        }

        private void Release(List<World.CombatState> rented)
        {
            for (int i = 0; i < rented.Count; i++) _states.Return(rented[i]);
        }

        private CombatPlanResult BuildPath(Node node)
        {
            var kinds = new List<CombatActionKind>();
            var names = new List<string>();
            Node current = node;
            while (current != null && current.Action != CombatActionKind.None)
            {
                kinds.Add(current.Action);
                names.Add(current.Name);
                current = current.Parent;
            }
            kinds.Reverse();
            names.Reverse();
            return new CombatPlanResult
            {
                Found = true,
                Steps = kinds.ToArray(),
                StepNames = names.ToArray()
            };
        }

        private sealed class Node
        {
            public Node Parent;
            public CombatState State;
            public float Cost;
            public CombatActionKind Action;
            public string Name;
        }
    }
}
