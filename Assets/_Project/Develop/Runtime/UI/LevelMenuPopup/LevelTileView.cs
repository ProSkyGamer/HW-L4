#region

using System;
using DG.Tweening;
using Runtime.UI.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#endregion

namespace Runtime.UI.LevelMenuPopup
{
    public class LevelTileView : MonoBehaviour, IShowableView
    {
        public event Action Clicked;

        [SerializeField] private Image _background;
        [SerializeField] private TextMeshProUGUI _levelNumberText;
        [SerializeField] private Button _button;

        [SerializeField] private Color _activeColor;
        [SerializeField] private Color _completeColor;
        [SerializeField] private Color _blockedColor;

        private void OnEnable()
        {
            _button.onClick.AddListener(OnClick);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(OnClick);
        }

        public void SetLevel(string level)
        {
            _levelNumberText.text = level;
        }

        public void SetBlock()
        {
            _background.color = _blockedColor;
        }

        public void SetComplete()
        {
            _background.color = _completeColor;
        }

        public void SetActive()
        {
            _background.color = _activeColor;
        }

        public Tween Show()
        {
            transform.DOKill();

            return transform.DOScale(1, 0.1f).From(0).SetUpdate(true).SetEase(Ease.Linear).Play();
        }

        public Tween Hide()
        {
            transform.DOKill();

            return DOTween.Sequence();
        }

        private void OnClick()
        {
            Clicked?.Invoke();
        }
    }
}