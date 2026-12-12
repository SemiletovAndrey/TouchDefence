namespace Gameplay.Features.PlayerActions
{
    public interface IPlayerActionsPanelView
    {
        public PlayerActionElementView Create();
        public void Release(PlayerActionElementView view);
        public void SetVisible(bool visible);
    }
}