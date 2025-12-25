using RainingPug.Movement.GroundCheck;

namespace RainingPug.Movement.StateMachine.States
{
    public abstract class GroundState : PhysMovementState
    {
        private readonly IGroundChecker groundChecker;

        protected GroundState(IGroundChecker groundChecker)
        {
            this.groundChecker = groundChecker;
        }

        public override void UpdateSelf(float deltaTime)
        {
            if (groundChecker.CheckGround(movable))
            {
                return;
            }
            
            RaiseChangeState(MovementStateType.Flying);
        }
    }
}