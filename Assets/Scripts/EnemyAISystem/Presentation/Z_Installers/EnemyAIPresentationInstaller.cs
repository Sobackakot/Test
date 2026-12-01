using Lucky38.EnemyAI.Contracts.View;
using Zenject;

namespace Lucky38.EnemyAI.Presentation.Installers
{
    public sealed class EnemyAIPresentationInstaller : Installer<EnemyAIPresentationInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<IEntityViewModel>().To<EntityViewModel>().AsTransient();
        }
    }
}
