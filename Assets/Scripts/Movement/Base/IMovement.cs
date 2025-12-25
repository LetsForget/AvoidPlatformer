
using UnityEngine;

namespace RainingPug.Movement
{
    public interface IMovement
    {
        void Initialize(IMovable movable);
        void UpdateSelf(float deltaTime);
        void FixedUpdateSelf();
        
        void Move(Vector3 movement);
        
        void Jump();
        
        void Crouch();
    }
}