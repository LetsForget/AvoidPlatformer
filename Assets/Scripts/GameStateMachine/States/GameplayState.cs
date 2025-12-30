using System;
using Common.Inputs;
using Common.Inputs.Data;
using RainingPug.Character.Data;
using RainingPug.Levels;
using RainingPug.Movement;
using RainingPug.Services;
using RainingPug.Services.Animation;
using UnityEngine;

namespace RainingPug.GameStates.States
{
    public class GameplayState : GameState
    {
        private readonly IMovement movement;
        private readonly IAnimationController animation;
        private readonly IInputController<RainingPugCommands> inputController;

        private LevelContainer levelContainer;
        private CharacterContainer characterContainer;

        public override GameStateType Type => GameStateType.Gameplay;

        public GameplayState(IMovement movement, IAnimationController animation, IInputController<RainingPugCommands> inputController)
        {
            this.movement = movement;
            this.animation = animation;
            this.inputController = inputController;
        }

        public override void UpdateSelf(float deltaTime)
        {
            HandleInput(out var wasMoved);
            movement.UpdateSelf(deltaTime);
            HandleAnimation(wasMoved);
        }

        public override void FixedUpdateSelf()
        {
            movement.FixedUpdateSelf();
        }

        private void HandleInput(out bool wasMoved)
        {
            wasMoved = false;
            var deltaTime = Time.deltaTime;
            
            Span<KeyResult<RainingPugCommands>> results = stackalloc KeyResult<RainingPugCommands>[inputController.KeyCommandsCount];
            inputController.ReadKeys(results);

            foreach (var result in results)
            {
                switch (result.commandType)
                {
                    case RainingPugCommands.Jump when result.value:
                    {
                        movement.Jump();
                        break;
                    }
                    case RainingPugCommands.MoveRight when result.value:
                    {
                        movement.Move(Vector3.right, deltaTime);
                        animation.SetDirection(false);
                        wasMoved = true;
                        break;
                    }
                    case RainingPugCommands.MoveLeft when result.value:
                    {
                        movement.Move(Vector3.left, deltaTime);
                        animation.SetDirection(true);
                        wasMoved = true;
                        break;
                    }
                }
            }
        }

        private void HandleAnimation(bool wasMoved)
        {
            animation.SetFlying(movement.CurrentState == MovementStateType.Flying);
            animation.SetMoving(movement.CurrentState == MovementStateType.Moving && wasMoved);
        }
    }
}