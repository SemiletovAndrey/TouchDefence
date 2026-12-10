using Cysharp.Threading.Tasks;
using Gameplay.Features.Stages;
using Gameplay.Features.Stages.Presenters;
using Gameplay.Features.StateMachine;
using Persistance.Features.LevelProgression;
using Template.Features.NewInputFeature;
using Template.Features.Popups;
using UnityEngine;

namespace Gameplay.Features.GameplayStates
{
    public class WinState : EndGameState, IUpdatableState
    {
        private readonly ILevelCompletionService _levelCompletionService;
        private readonly IPopupSystem _popupSystem;

        public WinState(IInputProviderManager inputProviderManager,
            ILevelCompletionService levelCompletionService, IPopupSystem popupSystem) : base(inputProviderManager)
        {
            _levelCompletionService = levelCompletionService;
            _popupSystem = popupSystem;
        }

        public override void Enter()
        {
            base.Enter();
            
            Debug.Log("WIN STATE");
            _levelCompletionService.CompleteAsync().Forget();

            _popupSystem.Open<WinPopup, EmptyPopupPayload, IWinPopupView, WinPopupPresenter>(new());
        }

        public void Update(float deltaTime)
        {
        }
    }
}