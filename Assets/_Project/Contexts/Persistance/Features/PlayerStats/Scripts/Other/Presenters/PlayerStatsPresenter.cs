using System;
using Contexts.Scripts.Utilities.Reactive;
using Template.Features.UIExtensions;

namespace Persistance.Features.PlayerStats
{
    public class PlayerStatsPresenter : IDisposable
    {
        private readonly IReadOnlyVariable<int> _amountWins;
        
        private IconTextView _iconTextView;
        private IDisposable _disposable;
        
        public PlayerStatsPresenter(IPlayerStatsView playerStatsView, IPlayerStatsService playerStatsService)
        {
            _amountWins = playerStatsService.AmountWins;
            _iconTextView = playerStatsView.PlayerStatsIconTextView;

            Init();
        }
        
        public void Init()
        {
            UpdateTextView(_amountWins.Value);
            _iconTextView.SetVisibleIcon(false);

            _disposable = _amountWins.Subscribe(OnWinsUpdate);
        }
        
        public void Dispose()
        {
            _disposable?.Dispose();
            _disposable = null;
        }
        
        private void OnWinsUpdate(int arg1, int newValue)
        {
            UpdateTextView(newValue);
        }
        
        private void UpdateTextView(int value)
        {
            _iconTextView.SetText(value.ToString());
        }
    }
}