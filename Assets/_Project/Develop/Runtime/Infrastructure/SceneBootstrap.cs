using System.Collections;
using Runtime.Infrastructure.DI;
using Runtime.Utilities.SceneManagement;
using UnityEngine;

namespace Runtime.Infrastructure
{
    public abstract class SceneBootstrap : MonoBehaviour
    {
        public abstract void ProcessRegistrations(DIContainer container, IInputSceneArgs sceneArgs);
        
        public abstract IEnumerator Initialize();

        public abstract void Run();
    }
}