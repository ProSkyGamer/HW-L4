#region

using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

#endregion

namespace Runtime.UI.Core
{
    public abstract class PopupViewBase : MonoBehaviour, IShowableView
    {
        public event Action CloseRequested;

        [SerializeField] private CanvasGroup _mainGroup;
        [SerializeField] private Image _antiClicker;
        [SerializeField] private CanvasGroup _body;

        [SerializeField] private PopupAnimationTypes _animationType;
        private float _anticlickerMaxAlpha;

        private Tween _currentAnimation;

        private void Awake()
        {
            _mainGroup.alpha = 0;
            _anticlickerMaxAlpha = _antiClicker.color.a;
        }

        public void OnCloseButtonClicked()
        {
            CloseRequested?.Invoke();
        }

        public Tween Show()
        {
            KillCurrentAnimation();

            OnPreShow();

            gameObject.SetActive(true);

            Sequence sequence = PopupAnimationsCreator.CreateShowAnimation(_body, _antiClicker, _animationType, _anticlickerMaxAlpha);

            ModifyShowAnimation(sequence);

            sequence.OnComplete(OnPostShow);
            _mainGroup.alpha = 1;

            return sequence.SetUpdate(true).Play();
        }

        protected virtual void ModifyShowAnimation(Sequence sequence)
        {
        }

        protected virtual void ModifyHideAnimation(Sequence sequence)
        {
        }

        public Tween Hide()
        {
            KillCurrentAnimation();

            OnPreHide();

            _mainGroup.alpha = 0;

            Sequence sequence = PopupAnimationsCreator.CreateHideAnimation(_body, _antiClicker, _animationType, _anticlickerMaxAlpha);

            ModifyHideAnimation(sequence);

            sequence.OnComplete(OnPostHide);
            sequence.OnComplete(() => gameObject.SetActive(false));

            return sequence.SetUpdate(true).Play();
        }

        protected virtual void OnPreShow()
        {
        }

        protected virtual void OnPostShow()
        {
        }

        protected virtual void OnPreHide()
        {
        }

        protected virtual void OnPostHide()
        {
        }

        private void KillCurrentAnimation()
        {
            if (_currentAnimation != null)
                _currentAnimation.Kill();
        }

        private void OnDestroy()
        {
            KillCurrentAnimation();
        }
    }
}