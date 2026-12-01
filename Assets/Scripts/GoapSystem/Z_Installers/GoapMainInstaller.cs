using Lucky38.Goap.Application;
using Zenject;

namespace Lucky38.Goap.Installers
{
    public sealed class GoapMainInstaller : Installer<GoapMainInstaller>
    {
        public override void InstallBindings()
        {
            GoapApplicationInstaller.Install(Container);
        }
    }
}
