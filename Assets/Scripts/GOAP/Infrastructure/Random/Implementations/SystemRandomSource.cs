using Lucky38.Survival.Contracts.Random;

namespace Lucky38.Survival.Infrastructure.Random
{
    public sealed class SystemRandomSource : IRandomSource
    {
        private System.Random _random = new System.Random();

        public float NextFloat()
        {
            return (float)_random.NextDouble();
        }

        public void Reseed(int seed)
        {
            _random = seed == 0 ? new System.Random() : new System.Random(seed);
        }
    }
}
