using System;
using Cysharp.Threading.Tasks;
using Logging;
using RainingPug.UI;
using UI;

namespace RainingPug.GameStates.States
{
    public class MenuState : GameState
    {
        private readonly IUIManager<RPFrameKey> uiManager;
        private readonly ILogsWriter logsWriter;
        
        private readonly Action onStartPressed;

        
        private MainMenuFrame menuFrame;
        
        public override GameStateType Type => GameStateType.Menu;

        public MenuState(IUIManager<RPFrameKey> uiManager, ILogsWriter logsWriter)
        {
            this.uiManager = uiManager;
            this.logsWriter = logsWriter;

            onStartPressed = OnStartPressed;
        }
        
        public override async UniTask OnEnter()
        {
            menuFrame = await uiManager.ShowFrame(FrameType.Screen, RPFrameKey.MainMenu) as MainMenuFrame;

            if (!menuFrame)
            {
                logsWriter.LogError("Failed to open menu");
                return;
            }
                
            menuFrame.StartPressed += onStartPressed;
        }

        public override UniTask OnExit()
        {
            menuFrame.StartPressed -= onStartPressed;
            uiManager.HideFrame(FrameType.Screen);
            
            return UniTask.CompletedTask;
        }
        
        private void OnStartPressed()
        {
            RaiseChangeState(GameStateType.LevelInitializing);
        }
    }
}