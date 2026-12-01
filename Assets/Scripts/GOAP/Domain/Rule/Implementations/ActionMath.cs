using Lucky38.Survival.Contracts.Random;

namespace Lucky38.Survival.Domain.Rule
{
    internal sealed class ActionMath
    {
        private readonly IRandomSource _random;

        public ActionMath(IRandomSource random)
        {
            _random = random;
        }

        public float Duration(float baseDuration, float quality)
        {
            float qualityFactor = (80f - quality) / 100f;
            if (qualityFactor < 0f) qualityFactor = 0f;
            if (qualityFactor > 1f) qualityFactor = 1f;
            float timeMultiplier = 1f + qualityFactor * 0.4f;
            float jitter = (_random.NextFloat() * 2f - 1f) * 0.12f;
            float duration = baseDuration * timeMultiplier * (1f + jitter);
            if (duration < 0.1f) duration = 0.1f;
            return duration;
        }

        public float FailChance(float baseFailChance, float quality, float fatiguePenalty)
        {
            float qualityFactor = (80f - quality) / 100f;
            if (qualityFactor < 0f) qualityFactor = 0f;
            if (qualityFactor > 1f) qualityFactor = 1f;
            float chance = baseFailChance + qualityFactor * 0.3f + fatiguePenalty;
            if (chance < 0.01f) chance = 0.01f;
            if (chance > 0.75f) chance = 0.75f;
            return chance;
        }

        public float BreakChance(float quality)
        {
            float chance = 0.05f + (1f - quality / 100f) * 0.6f;
            if (chance < 0.05f) chance = 0.05f;
            if (chance > 0.6f) chance = 0.6f;
            return chance;
        }
    }
}
