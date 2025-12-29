using Cysharp.Threading.Tasks;
using RainingPug.Movement.GroundCheck;

namespace RainingPug.Movement.StateMachine.States
{
    public class CrouchState : GroundState
    {
        private bool crouching;
        
        public override MovementStateType Type => MovementStateType.Crouching;
        
        public CrouchState(IGroundChecker groundChecker) : base(groundChecker) { }

        public override UniTask OnEnter()
        {
            crouching = true;
            
            return base.OnEnter();
        }

        public override void UpdateSelf(float deltaTime)
        {
            base.UpdateSelf(deltaTime);

            if (crouching)
            {
                crouching = false;
                return;
            }
            
            RaiseChangeState(MovementStateType.Moving);
        }

        public override void Crouch()
        {
            crouching = true;
        }
    }
}