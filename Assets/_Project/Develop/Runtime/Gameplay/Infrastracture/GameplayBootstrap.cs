#region

using System;
using System.Collections;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Infrastructure;
using Runtime.Infrastructure.DI;
using Runtime.Utilities.CoroutinesManagement;
using Runtime.Utilities.SceneManagement;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Infrastracture
{
    public class GameplayBootstrap : SceneBootstrap
    {
        [SerializeField] private TestGameplay _testGameplay;

        private DIContainer _container;

        private GameplayInputArgs _gameplayInputArgs;
        private EntitiesLiveContext _entitiesLiveContext;

        public override void ProcessRegistrations(DIContainer container, IInputSceneArgs sceneArgs)
        {
            if (sceneArgs is not GameplayInputArgs gameplayInputArgs)
                throw new ArgumentException($"Arguments for scene does not match {sceneArgs.GetType()}");

            _gameplayInputArgs = gameplayInputArgs;

            _container = container;

            GameplayContextRegistrations.ProcessRegistrations(container);
        }

        public override IEnumerator Initialize()
        {
            Debug.Log($"Scene now level {_gameplayInputArgs.LevelNumber}");

            _entitiesLiveContext = _container.Resolve<EntitiesLiveContext>();
            _testGameplay.Initialize(_container);

            yield break;
        }

        public override void Run()
        {
            Debug.Log("Старт геймплейной сцены");

            _testGameplay.Run();
        }

        private void Update()
        {
            _entitiesLiveContext?.Update(Time.deltaTime);

            if (Input.GetKeyDown(KeyCode.Space))
            {
                SceneSwitcherService sceneSwitcherService = _container.Resolve<SceneSwitcherService>();
                ICoroutinesPerformer coroutinePerformer = _container.Resolve<ICoroutinesPerformer>();
                coroutinePerformer.StartPerform(sceneSwitcherService.ProcessSwitchTo(Scenes.MainMenu));
            }
        }
    }
}