namespace RainingPug.Levels
{
    public class SingleLevelController : ILevelController
    {
        public LevelInfo CurrentLevel { get; }
        
        public SingleLevelController(LevelInfo oneLevelInfo)
        {
            CurrentLevel = oneLevelInfo;
        }
        
        public void SetLevel(LevelInfo level)
        {
            // dummy class for test
        }
    }
}