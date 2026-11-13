#region

using Runtime.UI.Core;
using UnityEngine;

#endregion

namespace Runtime.UI.MainMenu
{
    public class MainMenuPopupService : PopupService
    {
        private readonly MainMenuUIRoot _root;

        public MainMenuPopupService(ViewFactory viewFactory, ProjectsPresentersFactory presentersFactory, MainMenuUIRoot root) : base(viewFactory,
            presentersFactory)
        {
            _root = root;
        }

        protected override Transform PopupLayer => _root.PopupsLayer;
    }
}