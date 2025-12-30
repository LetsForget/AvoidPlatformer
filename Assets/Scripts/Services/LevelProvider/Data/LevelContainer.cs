using Common;
using UnityEngine;

namespace RainingPug.Levels
{
    public class LevelContainer : MonoBehaviour
    {
        [field: SerializeField] public Camera Camera { get; private set; }
        [field: SerializeField] public Transform SpawnPoint { get; private set; }
        [field: SerializeField] public SpriteFromAtlas[] Sprites { get; private set; }

        private void OnValidate()
        {
            Sprites = GetComponentsInChildren<SpriteFromAtlas>();
        }
    }
}