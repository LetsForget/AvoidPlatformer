using RainingPug.Movement;

namespace RainingPug.GameStates.States
{
    public class GameplayState : GameState
    {
        private IMovement movement;
        
        public override GameStateType Type => GameStateType.Gameplay;

        public GameplayState(IMovement movement)
        {
            this.movement = movement;
        }
    }
}