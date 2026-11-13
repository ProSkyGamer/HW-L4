#region

using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

#endregion

namespace Runtime.Utilities.SceneManagement
{
    public class SceneLoaderService
    {
        public IEnumerator LoadAsync(string sceneName, LoadSceneMode mode = LoadSceneMode.Single)
        {
            AsyncOperation wait = SceneManager.LoadSceneAsync(sceneName, mode);

            yield return new WaitWhile(() => wait is { isDone: false });
        }

        public IEnumerator UnloadAsync(string sceneName)
        {
            AsyncOperation wait = SceneManager.UnloadSceneAsync(sceneName);

            yield return new WaitWhile(() => wait is { isDone: false });
        }
    }
}