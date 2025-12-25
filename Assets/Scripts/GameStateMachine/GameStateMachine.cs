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
            var menuState = factory.FromNew<MenuState>();
            var gameplayState = factory.FromNew<GameplayState>();
            
            states = new Dictionary<GameStateType, GameState>
            {
                { GameStateType.Menu, menuState },
                { GameStateType.Gameplay, gameplayState }
            };
            
            InitializeStates();
        }
    }
}