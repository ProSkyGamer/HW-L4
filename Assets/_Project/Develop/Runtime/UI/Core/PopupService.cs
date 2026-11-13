#region

using System;
using System.Collections.Generic;
using Runtime.UI.CommonView;
using Runtime.UI.Core.TestPopup;
using Runtime.UI.LevelMenuPopup;
using UnityEngine;

#endregion

namespace Runtime.UI.Core
{
    public abstract class PopupService : IDisposable
    {
        private class PopupInfo
        {
            public PopupInfo(PopupViewBase view, Action closeCallback)
            {
                View = view;
                CloseCallback = closeCallback;
            }

            public PopupViewBase View { get; }
            public Action CloseCallback { get; }
        }

        protected ViewFactory ViewFactory;
        private readonly ProjectsPresentersFactory _presentersFactory;

        private readonly Dictionary<PopupPresenterBase, PopupInfo> _presentersToViewInfo = new();

        protected abstract Transform PopupLayer { get; }

        protected PopupService(ViewFactory viewFactory, ProjectsPresentersFactory presentersFactory)
        {
            ViewFactory = viewFactory;
            _presentersFactory = presentersFactory;
        }

        public TestPopupPresenter OpenTestPopup(Action closeCallback = null)
        {
            TestPopupView view = ViewFactory.CreateView<TestPopupView>(ViewIDs.TestPopupView, PopupLayer);

            TestPopupPresenter popup = _presentersFactory.CreateTestPopupPresenter(view);
            OnPopupCreated(popup, view, closeCallback);

            return popup;
        }

        public LevelsMenuPopupPresenter OpenLevelsMenuPopup(Action closeCallback = null)
        {
            LevelMenuPopupView view = ViewFactory.CreateView<LevelMenuPopupView>(ViewIDs.LevelsMenuPopup, PopupLayer);
            LevelsMenuPopupPresenter presenter = _presentersFactory.CreateLevelsMenuPopupPresenter(view);

            OnPopupCreated(presenter, view, closeCallback);

            return presenter;
        }

        public void ClosePopup(PopupPresenterBase popup)
        {
            popup.CloseRequested -= ClosePopup;

            popup.Hide(() =>
            {
                _presentersToViewInfo[popup].CloseCallback?.Invoke();

                DisposeFor(popup);
                _presentersToViewInfo.Remove(popup);
            });
        }

        private void DisposeFor(PopupPresenterBase popup)
        {
            popup.Dispose();
            ViewFactory.ReleaseView(_presentersToViewInfo[popup].View);
        }

        protected void OnPopupCreated(PopupPresenterBase popup, PopupViewBase view, Action closeCallback = null)
        {
            _presentersToViewInfo.Add(popup, new PopupInfo(view, closeCallback));

            popup.Initialize();
            popup.Show();

            popup.CloseRequested += ClosePopup;
        }

        public void Dispose()
        {
            foreach (KeyValuePair<PopupPresenterBase, PopupInfo> popup in _presentersToViewInfo)
            {
                popup.Key.CloseRequested -= ClosePopup;

                DisposeFor(popup.Key);
            }

            _presentersToViewInfo.Clear();
        }
    }
}