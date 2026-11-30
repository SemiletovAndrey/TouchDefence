namespace Persistance.Features.LevelProgression
{
    public interface ICurrentLevelService
    {
        public int Level { get; }
        public LevelConfig Config { get; }
    }
}