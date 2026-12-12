using Template.Features.UIExtensions;

namespace Gameplay.Features.PlayerActions
{
    public class PlayerActionsPanelView : SpawnableElementsListView<PlayerActionElementView>,  IPlayerActionsPanelView
    {
        public void SetVisible(bool visible) => gameObject.SetActive(visible);

        protected override void OnReleased(PlayerActionElementView element) => element.ResetView();
    }
}