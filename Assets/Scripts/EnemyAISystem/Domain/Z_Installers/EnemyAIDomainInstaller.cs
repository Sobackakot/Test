using Zenject;

namespace Lucky38.EnemyAI.Domain.Installers
{
    public sealed class EnemyAIDomainInstaller : Installer<EnemyAIDomainInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<IStateMachine>().To<EntityStateMachine>().AsTransient();
            Container.Bind(typeof(IPlaner<>)).To(typeof(Planer<>)).AsTransient();
        }
    }
}
