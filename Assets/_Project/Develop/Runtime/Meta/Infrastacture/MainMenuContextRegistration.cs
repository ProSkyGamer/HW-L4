#region

using Runtime.Infrastructure.DI;
using Runtime.UI;
using Runtime.UI.CommonView;
using Runtime.UI.Core;
using Runtime.UI.MainMenu;
using Runtime.Utilities.AssetsManager;
using UnityEngine;

#endregion

namespace Runtime.Meta.Infrastacture
{
    public class MainMenuContextRegistration
    {
        public static void ProcessRegistrations(DIContainer container)
        {
            Debug.Log("Registering really hard");

            container.RegisterAsSingle(CreateMainMenuUIRoot).NonLazy();
            container.RegisterAsSingle(CreateMainMenuPresentersFactory);
            container.RegisterAsSingle(CreateMainMenuScreenPresenter).NonLazy();
            container.RegisterAsSingle(CreateMainMenuPopupService);
        }

        private static MainMenuUIRoot CreateMainMenuUIRoot(DIContainer c)
        {
            ResourcesAssetsLoader resourcesAssetsLoader = c.Resolve<ResourcesAssetsLoader>();
            MainMenuUIRoot mainMenuUIRootPrefab = resourcesAssetsLoader.Load<MainMenuUIRoot>("View/MainMenu/MainMenuUIRoot");
            MainMenuUIRoot mainMenuUIRoot = Object.Instantiate(mainMenuUIRootPrefab);

            return mainMenuUIRoot;
        }

        private static MainMenuPresentersFactory CreateMainMenuPresentersFactory(DIContainer c)
        {
            return new MainMenuPresentersFactory(c);
        }

        private static MainMenuScreenPresenter CreateMainMenuScreenPresenter(DIContainer c)
        {
            MainMenuUIRoot uiRoot = c.Resolve<MainMenuUIRoot>();

            MainMenuScreenView mainMenuScreenView =
                c.Resolve<ViewFactory>().CreateView<MainMenuScreenView>(ViewIDs.MainMenuScreenView, uiRoot.HUDLayer);

            MainMenuPresentersFactory mainMenuPresentersFactory = c.Resolve<MainMenuPresentersFactory>();
            MainMenuScreenPresenter mainMenuScreenPresenter = mainMenuPresentersFactory.CreateMainMenuScreenPresenter(mainMenuScreenView);

            return mainMenuScreenPresenter;
        }

        private static MainMenuPopupService CreateMainMenuPopupService(DIContainer c)
        {
            return new MainMenuPopupService(c.Resolve<ViewFactory>(), c.Resolve<ProjectsPresentersFactory>(), c.Resolve<MainMenuUIRoot>());
        }
    }
}