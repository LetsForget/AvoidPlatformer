using System;
using RainingPug.Movement.GroundCheck;
using UnityEngine;

namespace RainingPug.Movement.StateMachine.States
{
    public class MovingState : GroundState
    {
        private DateTime lastJumpTime;
        
        public override MovementStateType Type => MovementStateType.Moving;
        
        public MovingState(IGroundChecker groundChecker) : base(groundChecker) { }

        public override void Move(Vector3 direction, float deltaTime)
        {
            var moveVector = direction * (movable.Config.movePower * deltaTime);
            movable.Rigidbody.AddForce(moveVector);
        }

        public override void Jump()
        {
            var jumpInterval = movable.Config.jumpInterval;
            var currTime = DateTime.Now;

            if ((currTime - lastJumpTime).TotalSeconds < jumpInterval)
            {
                return;
            }
            
            var jumpVector = Vector3.up * movable.Config.jumpPower;
            movable.Rigidbody.AddForce(jumpVector, ForceMode.Impulse);

            lastJumpTime = currTime;
        }
    }
}