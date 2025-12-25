using UnityEngine;
using Zenject;

namespace UI
{
    public class UIInstaller : MonoInstaller
    {
        [SerializeField] private UIContainer uiContainer;
        [SerializeField] private UIConfig uiConfig;
        
        public override void InstallBindings()
        {
            Container.Bind<UIManager>().AsSingle().WithArguments(uiContainer, uiConfig);
        }
    }
}