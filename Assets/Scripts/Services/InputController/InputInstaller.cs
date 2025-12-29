using UnityEngine;
using Zenject;

namespace RainingPug.Services
{
    public class InputInstaller : MonoInstaller
    {
        [SerializeField] private RPInputConfig inputConfig;

        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<RPInputController>().AsSingle().WithArguments(inputConfig);
        }
    }
}