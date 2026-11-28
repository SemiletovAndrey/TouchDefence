using Persistance.Features.EntityCore;

namespace Gameplay.Features.DefenceBuilding
{
    public class DefenseTargetService : IDefenseTargetService
    {
        private readonly IEntityWorld _entityWorld;
        private Entity _building;

        public DefenseTargetService(IEntityWorld entityWorld)
        {
            _entityWorld = entityWorld;
        }

        public Entity Building
        {
            get
            {
                if (_building == null)
                    _building = FindBuilding();

                return _building;
            }
        }

        public void Reset()
        {
            _building = null;
        }

        private Entity FindBuilding()
        {
            foreach (Entity entity in _entityWorld.Entities)
            {
                if (entity.Has<IsMainBuilding>())
                    return entity;
            }

            return null;
        }
    }
}