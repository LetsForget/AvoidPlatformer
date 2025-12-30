using RainingPug.Character.Data;
using RainingPug.Levels;

namespace RainingPug.Services
{
    public interface ICurrentLevelContainer
    {
        LevelContainer LevelContainer { get; set; }
        CharacterContainer CharacterContainer { get; set; }
    }
}