using Common.StateMachine;
using UnityEngine;

namespace RainingPug.Movement.StateMachine
{
    public abstract class PhysMovementState : State<MovementStateType>
    {
        protected IMovable movable;

        public void SetIMovable(IMovable movable)
        {
            this.movable = movable;
        }
        
        public virtual void Move(Vector3 direction, float deltaTime) { }
        
        public virtual void Jump() { }
        
        public virtual void Crouch() { }
    }
}