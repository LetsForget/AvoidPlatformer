using Common;
using ContentLoading;
using Logging.UnityConsoleLogging;
using UI;
using UnityEngine;
using Zenject;

namespace RainingPug
{
    public class BootstrapSceneInstaller : MonoInstaller
    {
        #region UI
        
        [Header("UI")]
        [SerializeField] private UIContainer uiContainer;
        [SerializeField] private UIConfig uiConfig;
        
        #endregion

        
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<CommonFactory>().AsSingle();
            
            Container.BindInterfacesAndSelfTo<AddressablesContentLoader>().AsSingle();
            Container.BindInterfacesAndSelfTo<RPUiManager>().AsSingle().WithArguments(uiContainer, uiConfig);
            Container.BindInterfacesAndSelfTo<UnityLogsWriter>().AsSingle();
        }
    }
}