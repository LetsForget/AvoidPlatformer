using RainingPug.Movement.GroundCheck;
using UnityEngine;

namespace RainingPug.Movement.StateMachine.States
{
    public class FlyingState : PhysMovementState
    {
        private readonly IGroundChecker groundChecker;
        
        public override MovementStateType Type => MovementStateType.Flying;

        public FlyingState(IGroundChecker groundChecker)
        {
            this.groundChecker = groundChecker;
        }

        public override void UpdateSelf(float deltaTime)
        {
            if (!groundChecker.CheckGround(movable))
            {
                return;
            }
            
            RaiseChangeState(MovementStateType.Moving);
        }

        public override void Move(Vector3 movement)
        {
            var airCoef= movable.Config.airMoveCoef;
            var finalMoveVector = movement * airCoef;
            
            movable.Rigidbody.AddForce(finalMoveVector);
        }
    }
}