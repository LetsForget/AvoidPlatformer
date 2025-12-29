using RainingPug.Character.Data;

namespace RainingPug.Character
{
    public interface ICharacterController
    {
        CharacterInfo CurrentCharacter { get; }
        
        void SetCharacter(CharacterInfo character);
    }
}