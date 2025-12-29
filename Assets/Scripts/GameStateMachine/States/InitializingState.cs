using Cysharp.Threading.Tasks;
using UI;

namespace RainingPug.GameStates.States
{
    public class InitializingState : GameState
    {
        private readonly IUIManager<RPFrameKey> uiManager;

        public override GameStateType Type => GameStateType.Initializing;

        public InitializingState(IUIManager<RPFrameKey> uiManager)
        {
            this.uiManager = uiManager;
        }
        
        public override async UniTask OnEnter()
        {
            await uiManager.Initialize();
            
            RaiseChangeState(GameStateType.Intro);
        }
    }
}