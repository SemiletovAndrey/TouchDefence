using Template.Features.ProjectInit;

namespace Gameplay.Features.PlayerInput
{
    public class PlayerInputFeature : BaseFeature
    {
        protected override void InstallBindings()
        {
            BindAsSingle<IScreenToGroundService, ScreenToGroundService>();
        }
    }
}