using Zenject;

namespace RainingPug.Services.Animation
{
    public class AnimationInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<AnimationController>().AsSingle();
        }
    }
}