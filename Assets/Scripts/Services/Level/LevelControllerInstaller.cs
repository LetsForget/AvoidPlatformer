using UnityEngine;
using Zenject;

namespace RainingPug.Levels
{
    public class LevelControllerInstaller : MonoInstaller
    {
        [SerializeField] private LevelInfo levelInfo;

        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<SingleLevelController>().AsSingle().WithArguments(levelInfo);
        }
    }
}