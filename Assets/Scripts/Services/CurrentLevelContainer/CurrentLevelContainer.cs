using RainingPug.Character.Data;
using RainingPug.Levels;

namespace RainingPug.Services
{
    public class CurrentLevelContainer : ICurrentLevelContainer
    {
        public LevelContainer LevelContainer { get; set; }
        public CharacterContainer CharacterContainer { get; set; }
    }
}