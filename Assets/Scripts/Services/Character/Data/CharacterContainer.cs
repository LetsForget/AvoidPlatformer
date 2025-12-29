using RainingPug.Movement;
using UnityEngine;

namespace RainingPug.Character.Data
{
    public class CharacterContainer : MonoBehaviour, IMovable
    {
        [field: SerializeField] public Animator Animator { get; private set; }
        [field: SerializeField] public Rigidbody Rigidbody { get; private set; }
        [field: SerializeField] public Transform GroundCheckTransform { get; private set; }
        [field: SerializeField] public MovableConfig Config { get; private set; }
    }
}