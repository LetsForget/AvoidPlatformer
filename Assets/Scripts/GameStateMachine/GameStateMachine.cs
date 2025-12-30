using System.Collections.Generic;
using Common;
using Common.StateMachine;
using RainingPug.GameStates.States;

namespace RainingPug.GameStates
{
    public class GameStateMachine : StateMachine<GameStateType, GameState>
    {
        public GameStateMachine(ICommonFactory factory)
        {
            var initializingState = factory.FromNew<InitializingState>();
            var introState = factory.FromNew<IntroState>();
            var menuState = factory.FromNew<MenuState>();
            var levelInitState = factory.FromNew<LevelInitializingState>();
            var gameplayState = factory.FromNew<GameplayState>();
            
            states = new Dictionary<GameStateType, GameState>
            {
                { GameStateType.Initializing, initializingState },
                { GameStateType.Intro, introState },
                { GameStateType.Menu, menuState },
                { GameStateType.LevelInitializing, levelInitState },
                { GameStateType.Gameplay, gameplayState }
            };
            
            InitializeStates();
        }
    }
}