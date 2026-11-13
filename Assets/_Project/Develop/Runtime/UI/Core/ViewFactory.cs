#region

using System;
using System.Collections.Generic;
using Runtime.UI.CommonView;
using Runtime.Utilities.AssetsManager;
using UnityEngine;
using Object = UnityEngine.Object;

#endregion

namespace Runtime.UI.Core
{
    public class ViewFactory
    {
        private readonly ResourcesAssetsLoader _resourcesAssetsLoader;

        private readonly Dictionary<string, string> _viewIDToResourcesPath = new()
        {
            { ViewIDs.CurrencyView, "View/Wallet/CurrencyView" },
            { ViewIDs.MainMenuScreenView, "View/MainMenu/MainMenuScreenView" },
            { ViewIDs.TestPopupView, "View/TestPopup" },
            { ViewIDs.LevelTileView, "View/LevelsMenuPopup/LevelTile" },
            { ViewIDs.LevelsMenuPopup, "View/LevelsMenuPopup/LevelMenuPopup" }
        };

        public ViewFactory(ResourcesAssetsLoader resourcesAssetsLoader)
        {
            _resourcesAssetsLoader = resourcesAssetsLoader;
        }

        public TView CreateView<TView>(string viewID, Transform parent = null) where TView : MonoBehaviour, IView
        {
            if (_viewIDToResourcesPath.TryGetValue(viewID, out string resourcePath) == false)
                throw new ArgumentException($"Resource path for {viewID} not found!");

            GameObject viewPrefab = _resourcesAssetsLoader.Load<GameObject>(resourcePath);
            GameObject instance = Object.Instantiate(viewPrefab, parent);
            TView view = instance.GetComponent<TView>();

            if (view == null)
                throw new InvalidOperationException($"Component with type {typeof(TView)} is not found on {viewPrefab.name} prefab!");

            return view;
        }

        public void ReleaseView<TView>(TView view) where TView : MonoBehaviour, IView
        {
            Object.Destroy(view.gameObject);
        }
    }
}