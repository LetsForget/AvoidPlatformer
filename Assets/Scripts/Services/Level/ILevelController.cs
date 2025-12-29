namespace RainingPug.Levels
{
    public interface ILevelController
    {
        LevelInfo CurrentLevel { get; }
        
        void SetLevel(LevelInfo level);
    }
}