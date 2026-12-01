using Lucky38.Survival.Infrastructure.Config;
using UnityEngine;
using Zenject;

namespace Lucky38.Survival.Installers
{
    [AddComponentMenu("Survival/Agent Context")]
    public sealed class SurvivalAgentContext : MonoInstaller
    {
        [SerializeField] private SurvivalBalanceConfig _config;

        public override void InstallBindings()
        {
            if (_config != null)
                Container.Bind<SurvivalBalanceConfig>().FromInstance(_config).AsSingle();
            SurvivalMainInstaller.Install(Container);
        }
    }
}
