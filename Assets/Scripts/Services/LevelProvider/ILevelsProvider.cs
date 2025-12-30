namespace RainingPug.Levels
{
    public interface ILevelsProvider
    {
        LevelInfo CurrentLevel { get; }
        
        void SetLevel(LevelInfo level);
    }
}