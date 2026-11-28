using Template.Features.ProjectInit;

namespace Gameplay.Features.DefenceBuilding
{
    public class DefenceBuildingFeature : BaseFeature
    {
        protected override void InstallBindings()
        {
            BindAsSingle<IDefenseTargetService, DefenseTargetService>();
        }
    }
}