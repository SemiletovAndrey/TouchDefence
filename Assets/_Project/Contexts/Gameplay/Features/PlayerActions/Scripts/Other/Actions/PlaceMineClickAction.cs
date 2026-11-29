using Gameplay.Features.EntityCore.Features.Attack;
using Persistance.Features.EntityCore;
using UnityEngine;

namespace Gameplay.Features.PlayerActions
{
    public class PlaceMineClickAction : IClickAction
    {
        private IEntityFactory _entityFactory;

        public PlaceMineClickAction(IEntityFactory entityFactory)
        {
            _entityFactory = entityFactory;
        }

        public void Execute(Vector3 worldPoint)
        {
            Entity mine = _entityFactory.Create(EntityType.Mine, worldPoint);
        }
    }
}