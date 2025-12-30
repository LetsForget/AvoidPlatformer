using Cysharp.Threading.Tasks;
using RainingPug.Movement.StateMachine;
using UnityEngine;

namespace RainingPug.Movement
{
    public class PhysicMovement : IMovement
    {
        private readonly PhysMovementStateMachine stateMachine;

        private IMovable movable;
        
        public MovementStateType CurrentState => stateMachine.CurrentState.Type;
        public float CurrentSpeed => movable.Rigidbody.linearVelocity.magnitude;
        
        public PhysicMovement(PhysMovementStateMachine stateMachine)
        {
            this.stateMachine = stateMachine;
            this.stateMachine.ChangeState(MovementStateType.Moving).Forget();
        }

        #region Life cycle

        public void Initialize(IMovable movable)
        {
            this.movable = movable;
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

        public void Move(Vector3 movement, float deltaTime)
        {
            stateMachine.CurrentState.Move(movement, deltaTime);
        }

        public void Jump()
        {
            stateMachine.CurrentState.Jump();
        }

        #endregion
    }
}