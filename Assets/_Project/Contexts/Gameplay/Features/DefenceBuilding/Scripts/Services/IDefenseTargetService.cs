using Persistance.Features.EntityCore;

namespace Gameplay.Features.DefenceBuilding
{
    public interface IDefenseTargetService
    {
        public Entity Building { get; }
        
        public void Reset();
    }
}