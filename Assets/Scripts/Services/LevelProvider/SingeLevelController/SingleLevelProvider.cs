namespace RainingPug.Levels
{
    public class SingleLevelProvider : ILevelsProvider
    {
        public LevelInfo CurrentLevel { get; }
        
        public SingleLevelProvider(LevelInfo oneLevelInfo)
        {
            CurrentLevel = oneLevelInfo;
        }
        
        public void SetLevel(LevelInfo level)
        {
            // dummy class for test
        }
    }
}