using Cysharp.Threading.Tasks;
using Template.Features.ProjectInit;

namespace Persistance.Features.PlayerStats
{
    public class PlayerStatFeature : BaseFeature
    {
        protected override void InstallBindings()
        {
            BindAsSingle<IPlayerStatsService, PlayerStatsService>();
        }

        protected override UniTask InitServices()
        {
            ResolveAs<IPlayerStatsService,  PlayerStatsService>().Init();
            return base.InitServices();
        }
    }
}