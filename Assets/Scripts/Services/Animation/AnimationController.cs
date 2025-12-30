using Animation;
using UnityEngine;

namespace RainingPug.Services.Animation
{
    public class AnimationController : IAnimationController
    {
        private static readonly int Moving = Animator.StringToHash("moving");
        private static readonly int Flying = Animator.StringToHash("flying");
        private static readonly int Crouch = Animator.StringToHash("crouch");
        
        private IAnimatedCharacter character;
        
        public void Initialize(IAnimatedCharacter character)
        {
            this.character = character;
        }

        public void SetMoving(bool value)
        {
            character.Animator.SetBool(Moving, value);
        }

        public void SetFlying(bool value)
        {
            character.Animator.SetBool(Flying, value);
        }

        public void SetCrouching(bool value)
        {
            character.Animator.SetBool(Crouch, value);
        }

        public void SetDirection(bool forward)
        {
            character.Animator.transform.localScale = new Vector3(forward ? 1f : -1f, 1f, 1f);
        }
    }
}