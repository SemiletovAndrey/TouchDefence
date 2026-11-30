using Cysharp.Threading.Tasks;

namespace Persistance.Features.LevelProgression
{
    public interface ILevelCompletionService
    {
        public UniTask CompleteAsync();
    }
}