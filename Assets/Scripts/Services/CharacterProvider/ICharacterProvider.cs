using RainingPug.Character.Data;

namespace RainingPug.Character
{
    public interface ICharacterProvider
    {
        CharacterInfo CurrentCharacter { get; }
        
        void SetCharacter(CharacterInfo character);
    }
}