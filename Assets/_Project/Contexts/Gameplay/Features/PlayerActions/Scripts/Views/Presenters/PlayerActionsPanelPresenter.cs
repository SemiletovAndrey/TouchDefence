using System;
using System.Collections.Generic;
using Template.Features.Presenters;

namespace Gameplay.Features.PlayerActions.Presenters
{
    public class PlayerActionsPanelPresenter : IDefaultClassPresenter
    {
        private sealed class Element
        {
            public PlayerActionElementView View;
            public PlayerActionElementPresenter Presenter;
        }

        private readonly IPlayerActionsPanelView _view;
        private readonly IPlayerActionsService _actions;
        private readonly IPresenterFactory _presenterFactory;

        private readonly List<Element> _elements = new();
        private IDisposable _availableSubscription;

        public PlayerActionsPanelPresenter(IPlayerActionsPanelView view, IPlayerActionsService actions,
            IPresenterFactory presenterFactory)
        {
            _view = view;
            _actions = actions;
            _presenterFactory = presenterFactory;
        }

        public void Init()
        {
            Rebuild(_actions.Available.Value);
            _availableSubscription = _actions.Available.Subscribe(OnAvailableChanged);
        }

        public void Dispose()
        {
            _availableSubscription?.Dispose();
            _availableSubscription = null;

            ReleaseElements();
        }

        private void OnAvailableChanged(IReadOnlyList<PlayerActionType> oldValue,
            IReadOnlyList<PlayerActionType> newValue) => Rebuild(newValue);

        private void Rebuild(IReadOnlyList<PlayerActionType> types)
        {
            ReleaseElements();

            foreach (PlayerActionType type in types)
            {
                PlayerActionElementView view = _view.Create();

                PlayerActionElementPresenter presenter =
                    _presenterFactory.Create<PlayerActionElementPresenter, IPlayerActionElementView>(
                        view, container => container.BindInstance(type));
                presenter.Init();

                _elements.Add(new Element { View = view, Presenter = presenter });
            }
            
            _view.SetVisible(types.Count > 0);
        }

        private void ReleaseElements()
        {
            foreach (Element element in _elements)
            {
                element.Presenter.Dispose();
                _view.Release(element.View);
            }

            _elements.Clear();
        }
    }
}