using System;
using UI;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace RainingPug.UI
{
    public class MainMenuFrame : Frame
    {
        public event Action StartPressed;
        public event Action SettingsPressed;
        public event Action QuitPressed;
        
        [SerializeField] private Button startButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;
        
        private UnityAction startPressed;
        private UnityAction settingsPressed;
        private UnityAction quitPressed;

        public override void Initialize()
        {
            startPressed = () => StartPressed?.Invoke();
            settingsPressed = () => SettingsPressed?.Invoke();
            quitPressed = () => QuitPressed?.Invoke();
        }

        public override UniTask Show()
        {
            startButton.onClick.AddListener(startPressed);
            settingsButton.onClick.AddListener(settingsPressed);
            quitButton.onClick.AddListener(quitPressed);
            
            return base.Show();
        }

        public override UniTask Hide()
        {
            startButton.onClick.RemoveAllListeners();
            settingsButton.onClick.RemoveAllListeners();
            quitButton.onClick.RemoveAllListeners();
            
            return base.Hide();
        }
    }
}