using Cysharp.Threading.Tasks;
using Persistance.Features.Wallet;
using Template.Features.Presenters;

namespace Gameplay.Features.Hud
{
    public class HudScreenPresenter : IScreenPresenter<HudScreenPayload>
    {
        private readonly IHudView _hudView;
        private readonly IPresenterFactory _presenterFactory;
        
        private WalletPresenter _walletPresenter;

        public HudScreenPresenter(IHudView hudView, IPresenterFactory presenterFactory)
        {
            _hudView = hudView;
            _presenterFactory = presenterFactory;
        }

        public void Init()
        {
            _walletPresenter = _presenterFactory.Create<WalletPresenter, IWalletView>(_hudView.WalletView);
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