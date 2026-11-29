#region

using System;
using System.Collections;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Features.AI.States;
using Runtime.Gameplay.Infrastracture.GameInput;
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
        private AIBrainsContext _aiBrainsContext;
        private IInputManager _inputManager;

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
            _aiBrainsContext = _container.Resolve<AIBrainsContext>();
            _inputManager = _container.Resolve<IInputManager>();

            yield break;
        }

        public override void Run()
        {
            Debug.Log("Старт геймплейной сцены");

            _testGameplay.Run();
            _inputManager.Enable();
        }

        private void Update()
        {
            _entitiesLiveContext?.Update(Time.deltaTime);
            _aiBrainsContext?.Update(Time.deltaTime);

            if (Input.GetKeyDown(KeyCode.Space))
            {
                SceneSwitcherService sceneSwitcherService = _container.Resolve<SceneSwitcherService>();
                ICoroutinesPerformer coroutinePerformer = _container.Resolve<ICoroutinesPerformer>();
                coroutinePerformer.StartPerform(sceneSwitcherService.ProcessSwitchTo(Scenes.MainMenu));
            }
        }
    }
}