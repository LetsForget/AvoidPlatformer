using RainingPug.Character.Data;

namespace RainingPug.Character
{
    public class SingleCharacterController : ICharacterController
    {
        public CharacterInfo CurrentCharacter { get; }
        
        public SingleCharacterController(CharacterInfo oneCharacterInfo)
        {
            CurrentCharacter = oneCharacterInfo;
        }
        
        public void SetCharacter(CharacterInfo level)
        {
            // dummy class for test
        }
    }
}