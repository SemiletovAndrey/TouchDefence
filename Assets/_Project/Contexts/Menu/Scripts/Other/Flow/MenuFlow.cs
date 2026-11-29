using System;
using System.Threading;
using Contexts.Gameplay;
using Cysharp.Threading.Tasks;
using Gameplay.Features.Hud;
using Menu.Features.MainMenu.Scripts;
using Persistance.Features.LevelProgression;
using Template.Features.GameStateMachine;
using Template.Features.ScreenNavigator;
using Template.Gameplay;
using Random = UnityEngine.Random;

namespace Menu.Scripts
{
    public class MenuFlow
    {
        private readonly IScreenNavigator _screenNavigator;
        private readonly IGameStateMachine _stateMachine;

        public MenuFlow(IScreenNavigator screenNavigator, IGameStateMachine stateMachine)
        {
            _screenNavigator = screenNavigator;
            _stateMachine = stateMachine;
        }

        public async UniTask ShowMainMenu(CancellationToken ct)
        {
            await _screenNavigator
                .NavigateTo<MainMenuItem, MainMenuScreenPayload>(new MainMenuScreenPayload(OnPlay))
                .AttachExternalCancellation(ct);
        }

        public async UniTask ShowHud(CancellationToken ct)
        {
            await _screenNavigator
                .NavigateTo<HudItem, HudScreenPayload>(new());
        }

        private void OnPlay(int level)
        {
            _stateMachine.Enter<GameplayState, GamePlayStatePayloads>(new (level));
        }
    }
}