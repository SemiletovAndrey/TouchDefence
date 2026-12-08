using Contexts.Gameplay.Scripts;
using Gameplay.Features.AI;
using Gameplay.Features.DefenceBuilding;
using Gameplay.Features.EntityCore;
using Gameplay.Features.GameplayStates;
using Gameplay.Features.PlayerActions;
using Gameplay.Features.PlayerInput;
using Gameplay.Features.Stages;
using Persistance.Features.EntityCore;
using Persistance.Features.GameLoopFeature;
using Template.Features.ClassFactory;
using Template.Features.GameFlow.Scripts;
using Template.Features.Popups;
using Template.Features.ProjectInit;
using UnityEngine;

namespace Gameplay.Scripts
{
    public class GameplaySceneInstaller : BaseInstaller
    {
        [SerializeField] private TestGameplay _testGameplay;

        public override void InstallBindings()
        {
            Container.Bind<IClassFactory>().To<ClassFactory>().AsSingle();

            base.InstallBindings();

            Container.BindInstance(new SceneFeatureSet(GetFeatures())).AsSingle();

            Container.BindInterfacesAndSelfTo<GameplaySceneEntryPoint>().AsSingle().NonLazy();

            Container.Bind<TestGameplay>().FromInstance(_testGameplay).AsSingle();
            Container.Bind<Camera>().FromInstance(Camera.main).AsSingle();
        }

        protected override void AddFeatures()
        {
            AddFeature<GameplayNavigationFeature>();
            AddFeature<EntityCoreFeature>();
            AddFeature<GameLoopFeature>();
            AddFeature<GameplayEntityCoreFeature>();
            AddFeature<AiBrainFeature>();
            AddFeature<GameplayStatesFeature>();
            AddFeature<StageFeature>();
            AddFeature<DefenceBuildingFeature>();
            AddFeature<PlayerInputFeature>();
            AddFeature<PlayerActionsFeature>();
            AddFeature<PopupsFeature>();
        }
    }
}