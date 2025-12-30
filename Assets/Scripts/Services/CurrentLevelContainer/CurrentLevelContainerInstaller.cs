using Zenject;

namespace RainingPug.Services
{
    public class CurrentLevelContainerInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<CurrentLevelContainer>().AsSingle();
        }
    }
}