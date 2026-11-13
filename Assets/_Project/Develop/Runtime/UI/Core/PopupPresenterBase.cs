#region

using System;
using System.Collections;
using DG.Tweening;
using Runtime.Utilities.CoroutinesManagement;
using UnityEngine;

#endregion

namespace Runtime.UI.Core
{
    public abstract class PopupPresenterBase : IPresenter
    {
        public event Action<PopupPresenterBase> CloseRequested;

        private readonly ICoroutinesPerformer _coroutinesPerformer;
        private Coroutine _process;

        protected abstract PopupViewBase PopupView { get; }

        protected PopupPresenterBase(ICoroutinesPerformer coroutinesPerformer)
        {
            _coroutinesPerformer = coroutinesPerformer;
        }

        public virtual void Initialize()
        {
        }

        public void Show()
        {
            KillProcess();

            _process = _coroutinesPerformer.StartPerform(ProcessShow());
        }

        public void Hide(Action callback = null)
        {
            KillProcess();

            _process = _coroutinesPerformer.StartPerform(ProcessHide());
        }

        protected virtual void OnPreShow()
        {
            PopupView.CloseRequested += OnCloseRequested;
        }

        protected void OnCloseRequested()
        {
            CloseRequested?.Invoke(this);
        }

        protected virtual void OnPostShow()
        {
        }

        protected virtual void OnPreHide()
        {
            PopupView.CloseRequested -= OnCloseRequested;
        }

        protected virtual void OnPostHide()
        {
        }

        private IEnumerator ProcessShow()
        {
            OnPreShow();

            yield return PopupView.Show().WaitForCompletion();

            OnPostShow();
        }

        private IEnumerator ProcessHide(Action callback = null)
        {
            OnPreHide();

            yield return PopupView.Hide().WaitForCompletion();

            OnPostHide();

            callback?.Invoke();
        }

        private void KillProcess()
        {
            if (_process != null)
                _coroutinesPerformer.StopPerform(_process);
        }

        public virtual void Dispose()
        {
            PopupView.CloseRequested -= OnCloseRequested;
            KillProcess();
        }
    }
}