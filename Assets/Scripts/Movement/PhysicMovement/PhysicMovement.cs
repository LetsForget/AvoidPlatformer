using RainingPug.Movement.StateMachine;
using UnityEngine;

namespace RainingPug.Movement
{
    public class PhysicMovement : IMovement
    {
        private readonly PhysMovementStateMachine stateMachine;

        public PhysicMovement(PhysMovementStateMachine stateMachine)
        {
            this.stateMachine = stateMachine;
        }

        #region Life cycle

        public void Initialize(IMovable movable)
        {
            stateMachine.SetMovable(movable);
        }

        public void UpdateSelf(float deltaTime)
        {
            stateMachine.CurrentState.UpdateSelf(deltaTime);
        }

        public void FixedUpdateSelf()
        {
            stateMachine.CurrentState.FixedUpdateSelf();
        }

        #endregion


        #region Interactions

        public void Move(Vector3 movement)
        {
            stateMachine.CurrentState.Move(movement);
        }

        public void Jump()
        {
            stateMachine.CurrentState.Jump();
        }

        public void Crouch()
        {
            stateMachine.CurrentState.Crouch();
        }

        #endregion
    }
}