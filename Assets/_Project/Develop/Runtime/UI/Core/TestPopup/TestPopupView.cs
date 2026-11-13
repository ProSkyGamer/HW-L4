#region

using DG.Tweening;
using TMPro;
using UnityEngine;

#endregion

namespace Runtime.UI.Core.TestPopup
{
    public class TestPopupView : PopupViewBase
    {
        [SerializeField] private TextMeshProUGUI _text;

        public void SetText(string text)
        {
            _text.text = text;
        }

        protected override void ModifyShowAnimation(Sequence sequence)
        {
            base.ModifyShowAnimation(sequence);

            sequence.Append(_text.DOFade(1, .2f).From(0));
        }
    }
}