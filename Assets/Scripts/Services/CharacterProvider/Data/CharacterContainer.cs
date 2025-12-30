using Animation;
using Common;
using RainingPug.Movement;
using UnityEngine;
using UnityEngine.U2D.Animation;

namespace RainingPug.Character.Data
{
    public class CharacterContainer : MonoBehaviour, IMovable, IAnimatedCharacter
    {
        [field: SerializeField] public Animator Animator { get; private set; }
        [field: SerializeField] public Rigidbody Rigidbody { get; private set; }
        [field: SerializeField] public Transform GroundCheckTransform { get; private set; }
        [field: SerializeField] public MovableConfig Config { get; private set; }
        [field: SerializeField] public SpriteLibrary SpriteLibrary { get; private set; }
    }
}