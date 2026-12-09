using Cysharp.Threading.Tasks;
using Gameplay.Features.PlayerInput;
using Gameplay.Features.StateMachine;
using Template.Features.NewInputFeature;
using UnityEngine;

namespace Gameplay.Features.GameplayStates
{
    public class PreparationState : State, IUpdatableState
    {
        private readonly IInputProviderManager _inputProviderManager;

        private bool _isOver;
        
        public bool IsOver => _isOver;

        public PreparationState(IInputProviderManager inputProviderManager)
        {
            _inputProviderManager = inputProviderManager;
        }

        public async override void Enter()
        {
            base.Enter();
            
            Debug.Log("ENTER PreparationState");
            
            _inputProviderManager.EnableProvider<DefenseInputProvider>();

            await StartTimer();
        }

        public void Update(float deltaTime)
        {
        }

        public override void Exit()
        {
            base.Exit();
        }

        private async UniTask StartTimer()
        {
            await UniTask.WaitForSeconds(3);
            _isOver = true;
        }
    }
}