namespace Gameplay.Features.PlayerActions
{
    public interface IClickRouter
    {
        public void Init();
        public void SetAction(IClickAction clickAction);
        public void ClearAction(IClickAction clickAction);
    }
}