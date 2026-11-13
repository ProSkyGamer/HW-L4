#region

using DG.Tweening;
using Runtime.UI.Core;
using TMPro;
using UnityEngine;

#endregion

namespace Runtime.UI.LevelMenuPopup
{
    public class LevelMenuPopupView : PopupViewBase
    {
        [SerializeField] private TextMeshProUGUI _title;
        [SerializeField] private LevelTileListView _levelTilesListView;

        public LevelTileListView LevelTilesListView => _levelTilesListView;

        public void SetTitle(string title)
        {
            _title.text = title;
        }

        protected override void ModifyShowAnimation(Sequence sequence)
        {
            base.ModifyShowAnimation(sequence);

            foreach (LevelTileView levelTleView in _levelTilesListView.Elements)
            {
                sequence.Append(levelTleView.Show());
                sequence.AppendInterval(.1f);
            }
        }
    }
}