using Gameplay.Features.AI;
using Gameplay.Features.PlayerActions;
using Gameplay.Features.PlayerInput;
using Persistance.Features.EntityCore;
using Template.Features.NewInputFeature;
using UnityEngine;
using Zenject;

namespace Contexts.Gameplay.Scripts
{
    public class TestGameplay : MonoBehaviour
    {
        private IEntityFactory _entityFactory;
        private IBrainsFactory _brainsFactory;
        private IClickRouter _clickRouter;
        private PlaceMineClickAction  _clickAction;
        private IInputProviderManager _inputProviderManager;

        private Entity _enemy1;
        private Entity _enemy2;

        [Inject]
        public void Construct(IEntityFactory entityFactory, IBrainsFactory brainsFactory, IClickRouter clickRouter,
            PlaceMineClickAction clickAction, IInputProviderManager inputProviderManager)
        {
            _entityFactory = entityFactory;
            _brainsFactory = brainsFactory;
            _clickRouter = clickRouter;
            _clickAction = clickAction;
            _inputProviderManager = inputProviderManager;
        }

        public void Run()
        {
            _inputProviderManager.EnableProvider<DefenseInputProvider>();
            
            _entityFactory.Create(EntityType.MainCastle, Vector3.zero);
            
            _enemy1 = _entityFactory.Create(EntityType.Bomber, Vector3.zero + Vector3.forward * 15);
            _enemy2 = _entityFactory.Create(EntityType.Bomber, Vector3.zero + Vector3.forward * -15);

            _brainsFactory.Create(_enemy1, EntityType.Bomber);
            _brainsFactory.Create(_enemy2, EntityType.Bomber);
            
            _clickRouter.SetAction(_clickAction);
        }
    }
}