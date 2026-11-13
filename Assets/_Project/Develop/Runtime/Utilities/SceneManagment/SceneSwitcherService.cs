#region

using System;
using System.Collections;
using Runtime.Infrastructure;
using Runtime.Infrastructure.DI;
using Runtime.Utilities.LoadingScreen;
using Object = UnityEngine.Object;

#endregion

namespace Runtime.Utilities.SceneManagement
{
    public class SceneSwitcherService
    {
        private readonly SceneLoaderService _sceneLoader;
        private readonly ILoadingScreen _loadingScreen;
        private readonly DIContainer _projectContainer;
        private DIContainer _currentSceneContainer;

        public SceneSwitcherService(SceneLoaderService sceneLoader, ILoadingScreen loadingScreen, DIContainer projectContainer)
        {
            _sceneLoader = sceneLoader;
            _loadingScreen = loadingScreen;
            _projectContainer = projectContainer;
        }

        public IEnumerator ProcessSwitchTo(string sceneName, IInputSceneArgs inputSceneArgs = null)
        {
            _loadingScreen.Show();

            _currentSceneContainer?.Dispose();

            yield return _sceneLoader.LoadAsync(Scenes.Empty);
            yield return _sceneLoader.LoadAsync(sceneName);

            SceneBootstrap sceneBootstrap = Object.FindObjectOfType<SceneBootstrap>();

            if (sceneBootstrap == null)
                throw new NullReferenceException($"Bootstrap for scene {sceneName} not found!");

            _currentSceneContainer = new DIContainer(_projectContainer);
            sceneBootstrap.ProcessRegistrations(_currentSceneContainer, inputSceneArgs);
            _currentSceneContainer.Initialize();

            yield return sceneBootstrap.Initialize();

            _loadingScreen.Hide();

            sceneBootstrap.Run();
        }
    }
}