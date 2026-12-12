using Cysharp.Threading.Tasks;
using Template.Features.ProjectInit;

namespace Gameplay.Features.PlayerActions
{
    public class PlayerActionsFeature : BaseFeature
    {
        protected override void InstallBindings()
        {
            BindAsSingle<IClickRouter, ClickRouter>();
            BindAsSingle<IPlayerActionsService, PlayerActionsService>();

            Container.Bind<IPlayerAction>().To<ExplosionClickAction>().AsSingle();
            Container.Bind<IPlayerAction>().To<PlaceMineClickAction>().AsSingle();
        }

        protected override UniTask InitServices()
        {
            ResolveAs<IClickRouter, ClickRouter>().Init();
            return base.InitServices();
        }
    }
}