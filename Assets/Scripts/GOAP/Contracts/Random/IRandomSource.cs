namespace Lucky38.Survival.Contracts.Random
{
    public interface IRandomSource
    {
        float NextFloat();
        void Reseed(int seed);
    }
}
