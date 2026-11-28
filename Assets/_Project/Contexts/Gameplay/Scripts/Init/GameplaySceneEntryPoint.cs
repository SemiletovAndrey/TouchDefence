using System.Threading;
using Contexts.Gameplay.Scripts;
using Cysharp.Threading.Tasks;
using Gameplay.Features.GameplayStates;
using Gameplay.Features.Hud;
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

        public GameplaySceneEntryPoint(IScreenNavigator screenNavigator, GameplayLoopService gameplayLoopService,
            IGameplayStatesContext gameplayStatesContext, IInputProviderManager inputProviderManager, TestGameplay testGameplay)
        {
            _screenNavigator = screenNavigator;
            _gameplayLoopService = gameplayLoopService;
            _gameplayStatesContext = gameplayStatesContext;
            _inputProviderManager = inputProviderManager;
            _testGameplay = testGameplay;
        }

        public UniTask Enter(CancellationToken lifetime)
        {
            HandleInputProvider();

            _screenNavigator.NavigateTo<HudItem, HudScreenPayload>(new());
            //_gameplayStatesContext.Run();
            _testGameplay.Run();
            _gameplayLoopService.Run();

            return UniTask.CompletedTask;
        }

        private void HandleInputProvider()
        {
            _inputProviderManager.CreateProvider<ArcheroInputProvider>();
        }
    }
}