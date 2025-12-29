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

        public override void Move(Vector3 direction, float deltaTime)
        {
            var coef= movable.Config.movePower * movable.Config.airMoveCoef * deltaTime;
            var finalMoveVector = direction * coef;
            
            movable.Rigidbody.AddForce(finalMoveVector);
        }
    }
}