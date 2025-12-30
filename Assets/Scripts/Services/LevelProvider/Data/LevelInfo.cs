using System;
using UnityEngine.AddressableAssets;

namespace RainingPug.Levels
{
    [Serializable]
    public struct LevelInfo
    {
        public AssetReference sceneRef;
        public AssetReference spriteAtlas;
    }
}