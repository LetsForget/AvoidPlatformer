using System.Linq;
using ContentLoading;
using Cysharp.Threading.Tasks;
using RainingPug.Character;
using RainingPug.Character.Data;
using RainingPug.Levels;
using RainingPug.Movement;
using RainingPug.Services;
using RainingPug.Services.Animation;
using UI;
using UnityEngine;
using UnityEngine.U2D;
using Object = UnityEngine.Object;

namespace RainingPug.GameStates.States
{
    public class LevelInitializingState : GameState
    {
        private readonly IUIManager<RPFrameKey> uiManager;
        
        private readonly IContentLoader contentLoader;
        private readonly ILevelsProvider levelsProvider;
        private readonly ICharacterProvider characterProvider;
        private readonly IMovement movement;
        private readonly IAnimationController animation;
        
        private readonly ICurrentLevelContainer curLevelContainer;

        private Frame<RPFrameKey> loadFrame;
        
        public override GameStateType Type => GameStateType.LevelInitializing;

        public LevelInitializingState(IUIManager<RPFrameKey> uiManager, IContentLoader contentLoader, 
            ILevelsProvider levelsProvider, ICharacterProvider characterProvider, IMovement movement, 
            IAnimationController animation, ICurrentLevelContainer curLevelContainer)
        {
            this.uiManager = uiManager;
            this.contentLoader = contentLoader;
            
            this.levelsProvider = levelsProvider;
            this.characterProvider = characterProvider;
            
            this.movement = movement;
            this.animation = animation;
            
            this.curLevelContainer = curLevelContainer;
        }
        
        public override async UniTask OnEnter()
        {
            loadFrame = await uiManager.ShowFrame(FrameType.Window, RPFrameKey.Loading);
            
            await InitializeLevel();
            await InitializeCharacter();
            
            RaiseChangeState(GameStateType.Gameplay);
        }

        public override async UniTask OnExit()
        {
            await loadFrame.Hide();
        }

        private async UniTask InitializeLevel()
        {
            var currentLevel = levelsProvider.CurrentLevel;
            
            var atlas = await contentLoader.Load<SpriteAtlas>(currentLevel.spriteAtlas);
            var scene = await contentLoader.LoadScene(currentLevel.sceneRef);
            var levelRootObject = scene.Scene.GetRootGameObjects()[0];
            curLevelContainer.LevelContainer = levelRootObject.GetComponent<LevelContainer>();

            foreach (var sprite in curLevelContainer.LevelContainer.Sprites)
            {
                sprite.SetSpriteAtlas(atlas);
            }
        }

        private async UniTask InitializeCharacter()
        {
            var charRef = characterProvider.CurrentCharacter.characterRef;
            var charAtlasRef = characterProvider.CurrentCharacter.spriteAtlasRef;
            
            var charAtlas = await contentLoader.Load<SpriteAtlas>(charAtlasRef);
            var characterOriginal = await contentLoader.LoadComponent<CharacterContainer>(charRef);
            
            var libraryAsset = characterOriginal.SpriteLibrary.spriteLibraryAsset;

            foreach (var category in libraryAsset.GetCategoryNames())
            {
                foreach (var label in libraryAsset.GetCategoryLabelNames(category).ToList())
                {
                    var sprite = charAtlas.GetSprite(label);
                    
                    libraryAsset.RemoveCategoryLabel(category, label, true);
                    libraryAsset.AddCategoryLabel(sprite, category, label);
                }
            }
            
            var spawnPoint = curLevelContainer.LevelContainer.SpawnPoint;
            curLevelContainer.CharacterContainer = (await Object.InstantiateAsync(characterOriginal, spawnPoint).ToUniTask())[0];
            curLevelContainer.CharacterContainer.transform.localPosition = Vector3.zero;
            
            movement.Initialize(curLevelContainer.CharacterContainer);
            animation.Initialize(curLevelContainer.CharacterContainer);
        }
    }
}