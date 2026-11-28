using System.Threading;
using Contexts.Gameplay.Scripts;
using Cysharp.Threading.Tasks;
using Gameplay.Features.GameplayStates;
using Gameplay.Features.Hud;
using Gameplay.Features.Input;
using Persistance.Features.EntityCore;
using Persistance.Features.GameLoopFeature;
using Template.Features.GameStateMachine;
using Template.Features.NewInputFeature;
using Template.Features.NewInputFeature.Scripts.Example;
using Template.Features.ScreenNavigator;
using UnityEngine;

namespace Gameplay.Scripts
{
    public class GameplaySceneEntryPoint : ISceneEntryPoint
    {
        private readonly IScreenNavigator _screenNavigator;
        private readonly IGameplayStatesContext _gameplayStatesContext;
        private readonly GameplayLoopService _gameplayLoopService;
        private readonly IInputProviderManager _inputProviderManager;
        private readonly TestGameplay _testGameplay;
        private readonly IEntityFactory _entityFactory;

        public GameplaySceneEntryPoint(IScreenNavigator screenNavigator, GameplayLoopService gameplayLoopService,
            IGameplayStatesContext gameplayStatesContext, IInputProviderManager inputProviderManager, TestGameplay testGameplay, IEntityFactory entityFactory)
        {
            _screenNavigator = screenNavigator;
            _gameplayLoopService = gameplayLoopService;
            _gameplayStatesContext = gameplayStatesContext;
            _inputProviderManager = inputProviderManager;
            _testGameplay = testGameplay;
            _entityFactory = entityFactory;
        }

        public UniTask Enter(CancellationToken lifetime)
        {
            HandleInputProvider();
            
            _entityFactory.Create(EntityType.MainCastle, Vector3.zero);

            _screenNavigator.NavigateTo<HudItem, HudScreenPayload>(new());
            _gameplayStatesContext.Run();
            _gameplayLoopService.Run();

            return UniTask.CompletedTask;
        }

        private void HandleInputProvider()
        {
            _inputProviderManager.CreateProvider<DefenseInputProvider>();
        }
    }
}