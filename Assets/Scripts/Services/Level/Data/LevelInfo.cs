using System;
using UnityEngine.AddressableAssets;
using UnityEngine.Serialization;

namespace RainingPug.Levels
{
    [Serializable]
    public struct LevelInfo
    {
        public AssetReference sceneRef;
    }
}