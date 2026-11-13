#region

using Runtime.Infrastructure.DI;

#endregion

namespace Runtime.UI.MainMenu
{
    public class MainMenuPresentersFactory
    {
        private readonly DIContainer _container;

        public MainMenuPresentersFactory(DIContainer container)
        {
            _container = container;
        }

        public MainMenuScreenPresenter CreateMainMenuScreenPresenter(MainMenuScreenView view)
        {
            return new MainMenuScreenPresenter(view, _container.Resolve<ProjectsPresentersFactory>(), _container.Resolve<MainMenuPopupService>());
        }
    }
}