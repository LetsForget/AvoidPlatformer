using RainingPug.Character.Data;

namespace RainingPug.Character
{
    public class SingleCharacterProvider : ICharacterProvider
    {
        public CharacterInfo CurrentCharacter { get; }
        
        public SingleCharacterProvider(CharacterInfo oneCharacterInfo)
        {
            CurrentCharacter = oneCharacterInfo;
        }
        
        public void SetCharacter(CharacterInfo level)
        {
            // dummy class for test
        }
    }
}