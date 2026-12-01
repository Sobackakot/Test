using Lucky38.EnemyAI.Domain.Installers;
using Lucky38.EnemyAI.Presentation.Installers;
using Zenject;

namespace Lucky38.EnemyAI.Installers
{
    public sealed class EnemyAIMainInstaller : Installer<EnemyAIMainInstaller>
    {
        public override void InstallBindings()
        {
            EnemyAIDomainInstaller.Install(Container);
            EnemyAIPresentationInstaller.Install(Container);
        }
    }
}
