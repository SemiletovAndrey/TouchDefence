using System;
using System.Collections.Generic;
using Contexts.Scripts.Utilities.Reactive;
using Persistance.Features.Wallet;
using Template.Features.Config.Local;
using Template.Features.Presenters;
using UnityEngine;

namespace Gameplay.Features.PlayerActions.Presenters
{
    public class PlayerActionElementPresenter : IDefaultClassPresenter
    {
        private readonly IPlayerActionElementView _view;
        private readonly PlayerActionType _type;
        private readonly IPlayerActionsService _actions;
        private readonly IWalletService _wallet;
        private readonly ILocalConfigService _localConfigService;

        private readonly List<IDisposable> _subscriptions = new();
        private int _cost;

        public PlayerActionElementPresenter(IPlayerActionElementView view, PlayerActionType type,
            IPlayerActionsService actions, IWalletService wallet, ILocalConfigService localConfigService)
        {
            _view = view;
            _type = type;
            _actions = actions;
            _wallet = wallet;
            _localConfigService = localConfigService;
        }

        public void Init()
        {
            IPlayerAction action = _actions.Get(_type);
            _cost = action.Cost;

            _view.SetIcon(_localConfigService.GetConfig<PlayerActionsConfig>().GetIcon(_type));
            _view.Select(_actions.Selected.Value == _type);

            _view.Clicked += OnClicked;
            _subscriptions.Add(_actions.Selected.Subscribe(OnSelectedChanged));

            if (_cost > 0)
            {
                Sprite currencyIcon = _localConfigService.GetConfig<CurrencyIconsConfig>()
                    .GetSpriteFor(action.CostCurrency);
                _view.SetCost(currencyIcon, _cost.ToString());

                IReadOnlyVariable<int> balance = _wallet.GetCurrency(action.CostCurrency);
                _view.SetAffordable(balance.Value >= _cost);
                _subscriptions.Add(balance.Subscribe(OnBalanceChanged));
            }
            else
            {
                _view.HideCost();
                _view.SetAffordable(true);
            }
        }

        public void Dispose()
        {
            _view.Clicked -= OnClicked;

            foreach (IDisposable subscription in _subscriptions)
                subscription.Dispose();

            _subscriptions.Clear();
        }

        private void OnClicked()
        {
            if (_actions.Available.Value.Count == 1)
                return;

            bool isSelected = _actions.Selected.Value == _type;
            _actions.Select(isSelected ? PlayerActionType.None : _type);
        }

        private void OnSelectedChanged(PlayerActionType oldValue, PlayerActionType newValue) =>
            _view.Select(newValue == _type);

        private void OnBalanceChanged(int oldValue, int newValue) =>
            _view.SetAffordable(newValue >= _cost);
    }
}