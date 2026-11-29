using Gameplay.Features.EntityCore.Features.Scripts.Other.Recipes;
using Template.Features.ProjectInit;

namespace Gameplay.Features.EntityCore
{
    public class GameplayEntityCoreFeature : BaseFeature
    {
        protected override void InstallBindings()
        {
            BindAsSingle<IEntityConfigService, EntityConfigService>();
            
            Container.BindInterfacesTo<MainBuildingEntityRecipe>().AsSingle();
            Container.BindInterfacesTo<BomberEntityRecipe>().AsSingle();
            Container.BindInterfacesTo<ExplosionEntityRecipe>().AsSingle();
            Container.BindInterfacesTo<MineEntityRecipe>().AsSingle();
        }
    }
}
