using System;
using Cysharp.Threading.Tasks;
using Logging;
using RainingPug.UI;
using UI;
using UnityEngine;

namespace RainingPug.GameStates.States
{
    public class MenuState : GameState
    {
        private readonly IUIManager uiManager;
        private readonly ILogsWriter logsWriter;
        
        private MainMenuFrame menuFrame;

        private Action onStartPressed;
        private Action onSettingsPressed;
        private Action onQuitPressed;
        
        public override GameStateType Type => GameStateType.Menu;

        public MenuState(IUIManager uiManager, ILogsWriter logsWriter)
        {
            this.uiManager = uiManager;
            this.logsWriter = logsWriter;

            onStartPressed = OnStartPressed;
            onSettingsPressed = OnSettingsPressed;
            onQuitPressed = OnQuitPressed;
        }
        
        public override async UniTask OnEnter()
        {
            menuFrame = await uiManager.ShowFrame(FrameType.Screen, FrameKey.MainMenu) as MainMenuFrame;

            if (!menuFrame)
            {
                logsWriter.LogError("Failed to open menu");
                return;
            }
                
            menuFrame.StartPressed += onStartPressed;
            menuFrame.SettingsPressed += onSettingsPressed;
            menuFrame.QuitPressed += onQuitPressed;
        }

        public override UniTask OnExit()
        {
            menuFrame.StartPressed -= onStartPressed;
            menuFrame.SettingsPressed -= onSettingsPressed;
            menuFrame.QuitPressed -= onQuitPressed;
            
            uiManager.HideFrame(FrameType.Screen);
            
            return UniTask.CompletedTask;
        }

        
        private void OnStartPressed()
        {
            RaiseChangeState(GameStateType.LevelSelect);
        }

        private void OnSettingsPressed()
        {
            logsWriter.Log("SettingsPressed");
        }
        
        private void OnQuitPressed()
        {
            logsWriter.Log("QuitPressed");
            Application.Quit();
        }
    }
}