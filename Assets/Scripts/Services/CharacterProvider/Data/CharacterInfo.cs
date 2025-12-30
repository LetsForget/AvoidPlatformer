using System;
using UnityEngine.AddressableAssets;

namespace RainingPug.Character.Data
{
    [Serializable]
    public struct CharacterInfo
    {
        public AssetReference characterRef;
        public AssetReference spriteAtlasRef;
    }
}