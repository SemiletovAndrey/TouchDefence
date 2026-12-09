using System;
using Contexts.Scripts.Utilities.Reactive;
using Persistance.Features.EntityCore;
using UnityEngine;

namespace Gameplay.Features.EntityCore.Features.Attack
{
    [RequireComponent(typeof(Animator))]
    public class SplashAttackView : EntityView
    {
        private static readonly int AttackKey = Animator.StringToHash("Attack");
        private static readonly int AttackSpeedKey = Animator.StringToHash("AttackSpeed");
        private static readonly int CancelKey = Animator.StringToHash("AttackCancel");

        [SerializeField] private Animator _animator;
        [SerializeField] private float _clipWindUpDuration = 0.6f;

        private IDisposable _startDisposable;
        private IDisposable _cancelDisposable;
        private ReactiveVariable<float> _delayTime;

        protected override void OnEntityStartWork(Entity entity)
        {
            _delayTime = entity.Get<AttackDelayTime>();

            _startDisposable = entity.Get<StartAttackEvent>().Subscribe(OnStartAttack);
            _cancelDisposable = entity.Get<AttackCancelEvent>().Subscribe(OnCancel);
        }

        private void OnStartAttack()
        {
            _animator.SetFloat(AttackSpeedKey, _clipWindUpDuration / _delayTime.Value);
            _animator.SetTrigger(AttackKey);
        }

        private void OnCancel()
        {
            _animator.SetTrigger(CancelKey);
        }

        public override void Cleanup(Entity entity)
        {
            base.Cleanup(entity);
            _startDisposable?.Dispose();
            _cancelDisposable?.Dispose();
        }
    }
}