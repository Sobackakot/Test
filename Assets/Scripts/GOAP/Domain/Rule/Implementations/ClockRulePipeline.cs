using System.Collections.Generic;
using Lucky38.Survival.Domain.Action;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Rule
{
    internal sealed class ClockRulePipeline
    {
        private readonly List<IClockRule> _rules;
        private readonly List<IClockMessageRule> _messages;

        public ClockRulePipeline(List<IClockRule> rules, List<IClockMessageRule> messages)
        {
            _rules = rules ?? new List<IClockRule>();
            _messages = messages ?? new List<IClockMessageRule>();
        }

        public string Advance(WorldState state, IActionLogic action, bool idle, float deltaSeconds, SurvivalBalance balance)
        {
            if (state == null || balance == null || deltaSeconds <= 0f) return null;
            var context = new ClockContext
            {
                Delta = deltaSeconds,
                Idle = idle,
                Action = action,
                Balance = balance,
                HungerWasFine = state.Hunger <= balance.EatHungerThreshold,
                ThirstWasFine = state.Thirst <= balance.DrinkThirstThreshold,
                EnergyWasFine = state.Energy >= balance.RestEnergyThreshold,
                FireWasLit = state.FireFuel > 0f,
                ItemsBefore = state.Inventory.CountAll
            };
            for (int i = 0; i < _rules.Count; i++) _rules[i].Apply(state, context);
            for (int i = 0; i < _messages.Count; i++)
            {
                string message = _messages[i].TryMessage(state, context);
                if (!string.IsNullOrEmpty(message)) return message;
            }
            return null;
        }
    }
}
