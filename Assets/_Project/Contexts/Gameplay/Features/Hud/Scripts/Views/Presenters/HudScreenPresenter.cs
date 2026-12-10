using Cysharp.Threading.Tasks;
using Gameplay.Features.EntityCore.Features.LifeCycle;
using Gameplay.Features.EntityCore.Features.LifeCycle.Presenters;
using Gameplay.Features.GameplayStates;
using Persistance.Features.Wallet;
using Template.Features.Presenters;
using Template.Features.UIExtensions;

namespace Gameplay.Features.Hud
{
    public class HudScreenPresenter : IScreenPresenter<HudScreenPayload>
    {
        private readonly IHudView _hudView;
        private readonly IPresenterFactory _presenterFactory;

        private WalletPresenter _walletPresenter;
        private GameplayStatePresenter _gameplayStatePresenter;
        private EntityHealthDisplayPresenter _entityHealthDisplayPresenter;

        public HudScreenPresenter(IHudView hudView, IPresenterFactory presenterFactory)
        {
            _hudView = hudView;
            _presenterFactory = presenterFactory;
        }

        public void Init()
        {
            _walletPresenter = _presenterFactory.Create<WalletPresenter, IWalletView>(_hudView.WalletView);
            _gameplayStatePresenter =
                _presenterFactory.Create<GameplayStatePresenter, TextView>(_hudView.StageTextView);
            _gameplayStatePresenter.Init();

            _entityHealthDisplayPresenter =
                _presenterFactory.Create<EntityHealthDisplayPresenter, IEntitiesHealthDisplay>(_hudView
                    .EntitiesHealthDisplay);
        }

        public UniTask Activate(HudScreenPayload payload)
        {
            return UniTask.CompletedTask;
        }

        public void Dispose()
        {
        }
    }
}