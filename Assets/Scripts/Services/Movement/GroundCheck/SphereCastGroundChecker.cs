using UnityEngine;

namespace RainingPug.Movement.GroundCheck
{
    public class SphereCastGroundChecker : IGroundChecker
    {
        private readonly LayerMask groundLayer;

        public SphereCastGroundChecker(LayerMask groundLayer)
        {
            this.groundLayer = groundLayer;
        }
        
        public bool CheckGround(IMovable movable)
        {
            var position = movable.GroundCheckTransform.position;
            var radius = movable.Config.groundRadius;
            
            return Physics.CheckSphere(position, radius, groundLayer);
        }
    }
}