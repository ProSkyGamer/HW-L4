#region

using System.Collections.Generic;
using Runtime.UI.Core;
using Runtime.UI.Wallet;

#endregion

namespace Runtime.UI.MainMenu
{
    public class MainMenuScreenPresenter : IPresenter
    {
        private readonly MainMenuScreenView _view;
        private readonly ProjectsPresentersFactory _projectsPresentersFactory;
        private readonly MainMenuPopupService _popupService;

        private readonly List<IPresenter> _presenters = new();

        public MainMenuScreenPresenter(MainMenuScreenView view, ProjectsPresentersFactory projectsPresentersFactory,
            MainMenuPopupService popupService)
        {
            _view = view;
            _projectsPresentersFactory = projectsPresentersFactory;
            _popupService = popupService;
        }

        public void Initialize()
        {
            _view.OpenLevelsMenuButtonClicked += OnOpenLevelsMenuButtonClicked;

            CreateWallet();

            foreach (IPresenter presenter in _presenters)
            {
                presenter.Initialize();
            }
        }

        private void OnOpenLevelsMenuButtonClicked()
        {
            _popupService.OpenLevelsMenuPopup();
        }

        private void CreateWallet()
        {
            WalletPresenter walletPresenter = _projectsPresentersFactory.CreateWalletPresenter(_view.WalletView);
            _presenters.Add(walletPresenter);
        }

        public void Dispose()
        {
            foreach (IPresenter presenter in _presenters)
            {
                presenter.Dispose();
            }
        }
    }
}