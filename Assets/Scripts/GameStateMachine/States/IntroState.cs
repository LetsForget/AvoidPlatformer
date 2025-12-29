using Cysharp.Threading.Tasks;
using UI;

namespace RainingPug.GameStates.States
{
    public class IntroState : GameState
    {
        private readonly IUIManager<RPFrameKey> uiManager;
        
        public override GameStateType Type => GameStateType.Intro;

        public IntroState(IUIManager<RPFrameKey> uiManager)
        {
            this.uiManager = uiManager;
        }
        
        public override async UniTask OnEnter()
        {
            var introFrame = await uiManager.ShowFrame(FrameType.Screen, RPFrameKey.Intro);
            
            await introFrame.Hide();
            
            RaiseChangeState(GameStateType.Menu);
        }
    }
}