using System;
using Common.Inputs;
using Common.Inputs.Data;
using ContentLoading;
using Cysharp.Threading.Tasks;
using RainingPug.Character;
using RainingPug.Character.Data;
using RainingPug.Levels;
using RainingPug.Movement;
using RainingPug.Services;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RainingPug.GameStates.States
{
    public class GameplayState : GameState
    {
        private readonly IContentLoader contentLoader;
        private readonly ILevelController levelController;
        private readonly ICharacterController characterController;
        private readonly IMovement movement;
        private readonly IInputController<RainingPugCommands> inputController;

        private LevelContainer levelContainer;
        private CharacterContainer characterContainer;

        public override GameStateType Type => GameStateType.Gameplay;

        public GameplayState(IContentLoader contentLoader, ILevelController levelController,
            ICharacterController characterController, IMovement movement, IInputController<RainingPugCommands> inputController)
        {
            this.contentLoader = contentLoader;
            this.levelController = levelController;
            this.characterController = characterController;
            this.movement = movement;
            this.inputController = inputController;
        }

        public override async UniTask OnEnter()
        {
            var currentLevel = levelController.CurrentLevel;
 
            var scene = await contentLoader.LoadScene(currentLevel.sceneRef);

            var levelRootObject = scene.Scene.GetRootGameObjects()[0];
            levelContainer = levelRootObject.GetComponent<LevelContainer>();
            
            var charRef = characterController.CurrentCharacter.characterRef;
            var characterOriginal = await contentLoader.Load<CharacterContainer>(charRef);

            var spawnPoint = levelContainer.SpawnPoint;
            characterContainer = (await Object.InstantiateAsync(characterOriginal, spawnPoint).ToUniTask())[0];
            movement.Initialize(characterContainer);
        }

        public override void UpdateSelf(float deltaTime)
        {
            HandleInput();
            movement.UpdateSelf(deltaTime);
        }

        public override void FixedUpdateSelf()
        {
            movement.FixedUpdateSelf();
        }

        private void HandleInput()
        {
            var deltaTime = Time.deltaTime;
            
            Span<KeyResult<RainingPugCommands>> results = stackalloc KeyResult<RainingPugCommands>[inputController.KeyCommandsCount];
            inputController.ReadKeys(results);

            foreach (var result in results)
            {
                HandleResult(result);
            }

            return;
            
            void HandleResult(KeyResult<RainingPugCommands> result)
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
                        break;
                    }
                    case RainingPugCommands.MoveLeft when result.value:
                    {
                        movement.Move(Vector3.left, deltaTime);
                        break;
                    }
                    case RainingPugCommands.Crouch when result.value:
                    {
                        movement.Crouch();
                        break;
                    }
                }
            }
        }
    }
}