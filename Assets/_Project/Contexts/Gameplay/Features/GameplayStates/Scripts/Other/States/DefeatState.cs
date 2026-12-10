using Cysharp.Threading.Tasks;
using Gameplay.Features.Stages;
using Gameplay.Features.Stages.Presenters;
using Gameplay.Features.StateMachine;
using Template.Features.GameStateMachine;
using Template.Features.NewInputFeature;
using Template.Features.Popups;
using UnityEngine;

namespace Gameplay.Features.GameplayStates
{
    public class DefeatState : EndGameState, IUpdatableState
    {
        private readonly IPopupSystem _popupSystem;
        
        public DefeatState(IInputProviderManager inputProviderManager, IPopupSystem popupSystem) : base(inputProviderManager)
        {
            _popupSystem = popupSystem;
        }

        public override void Enter()
        {
            base.Enter();
            
            _popupSystem.Open<DefeatPopup, EmptyPopupPayload, IDefeatPopupView, DefeatPopupPresenter>(new());

        }

        public void Update(float deltaTime)
        {
        }
    }
}