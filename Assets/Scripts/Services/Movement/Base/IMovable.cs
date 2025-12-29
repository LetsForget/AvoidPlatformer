using UnityEngine;

namespace RainingPug.Movement
{
    public interface IMovable
    {
        Rigidbody Rigidbody { get; }
        Transform GroundCheckTransform { get; }
        MovableConfig Config { get; }
    }
}