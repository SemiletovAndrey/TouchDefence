using Contexts.Scripts.Utilities.Reactive;
using Persistance.Features.User.Features.JsonUser;
using Template.Features.DataStorage;

namespace Persistance.Features.PlayerStats
{
    public interface IPlayerStatsService : IDataReader<PlayerData>, IDataWriter<PlayerData>
    {
        public IReadOnlyVariable<int> AmountWins { get; }

        public void AddWinsCount();
    }
}