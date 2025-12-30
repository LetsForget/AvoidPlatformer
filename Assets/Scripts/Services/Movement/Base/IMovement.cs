
using UnityEngine;

namespace RainingPug.Movement
{
    public interface IMovement
    {
        MovementStateType CurrentState { get; }
        float CurrentSpeed { get; }
        
        void Initialize(IMovable movable);
        void UpdateSelf(float deltaTime);
        void FixedUpdateSelf();
        
        void Move(Vector3 movement, float deltaTime);
        void Jump();
    }
}