using Persistance.Features.Wallet;

namespace Gameplay.Features.PlayerActions
{
    public interface IPlayerAction : IClickAction
    {
        public PlayerActionType Type { get; }
        public CurrencyTypes CostCurrency { get; }
        public int Cost { get; }
    }
        
}