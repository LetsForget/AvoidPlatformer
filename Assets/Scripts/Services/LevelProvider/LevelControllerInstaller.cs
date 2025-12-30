using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace RainingPug.Levels
{
    public class LevelControllerInstaller : MonoInstaller
    {
        [SerializeField] private LevelInfo levelInfo;

        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<SingleLevelProvider>().AsSingle().WithArguments(levelInfo);
        }
    }
}