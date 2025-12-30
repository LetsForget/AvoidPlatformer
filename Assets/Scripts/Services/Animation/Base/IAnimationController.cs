using Animation;

namespace RainingPug.Services.Animation
{
    public interface IAnimationController
    {
        void Initialize(IAnimatedCharacter character);

        void SetMoving(bool value);
        
        void SetFlying(bool value);
        
        void SetCrouching(bool value);

        void SetDirection(bool forward);
    }
}