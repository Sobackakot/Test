using Lucky38.Survival.Contracts.Config;
using Zenject;

namespace Lucky38.Survival.Infrastructure.Config
{
    public sealed class SurvivalBalanceProvider : ISurvivalBalanceProvider
    {
        private readonly DefaultBalanceFactory _defaults;
        private readonly SurvivalBalanceConfig _config;

        public SurvivalBalanceProvider(DefaultBalanceFactory defaults, [Inject(Optional = true)] SurvivalBalanceConfig config)
        {
            _defaults = defaults;
            _config = config;
        }

        public SurvivalBalanceSnapshot Capture()
        {
            if (_config == null) return _defaults.Create();
            return _config.ToSnapshot();
        }
    }
}
