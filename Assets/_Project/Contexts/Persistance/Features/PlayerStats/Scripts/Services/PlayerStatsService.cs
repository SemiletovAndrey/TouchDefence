using System;
using Contexts.Scripts.Utilities.Reactive;
using Persistance.Features.User.Features.JsonUser;
using Template.Features.DataStorage;

namespace Persistance.Features.PlayerStats
{
    public class PlayerStatsService : IPlayerStatsService, IDisposable
    {
        private IDataProvider<PlayerData> _playerDataProvider;

        private ReactiveVariable<int> _amountWins = new  ReactiveVariable<int>();

        public PlayerStatsService(IDataProvider<PlayerData> playerDataProvider)
        {
            _playerDataProvider = playerDataProvider;
        }

        public IReadOnlyVariable<int> AmountWins => _amountWins;

        public void Init()
        {
            _playerDataProvider.RegisterWriter(this);
            _playerDataProvider.RegisterReader(this);
        }

        public void Dispose()
        {
            _playerDataProvider.UnRegisterWriter(this);
            _playerDataProvider.UnRegisterReader(this);
        }

        public void AddWinsCount()
        {
            _amountWins.Value++;
        }

        public void ReadFrom(PlayerData data)
        {
            _amountWins.Value = data.AmountWins;
        }

        public void WriteTo(PlayerData data)
        {
            data.AmountWins = _amountWins.Value;
        }
    }
}