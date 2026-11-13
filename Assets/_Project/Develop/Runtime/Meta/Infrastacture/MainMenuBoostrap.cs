#region

using System.Collections;
using Runtime.Infrastructure;
using Runtime.Infrastructure.DI;
using Runtime.Meta.Features.Wallet;
using Runtime.Utilities.CoroutinesManagement;
using Runtime.Utilities.DataManager.DataProviders;
using Runtime.Utilities.SceneManagement;
using UnityEngine;

#endregion

namespace Runtime.Meta.Infrastacture
{
    public class MainMenuBoostrap : SceneBootstrap
    {
        private DIContainer _container;

        private WalletService _walletService;

        private PlayerDataProvider _playerDataProvider;

        private ICoroutinesPerformer _coroutinesPerformer;

        public override void ProcessRegistrations(DIContainer container, IInputSceneArgs sceneArgs)
        {
            _container = container;

            MainMenuContextRegistration.ProcessRegistrations(container);
        }

        public override IEnumerator Initialize()
        {
            _walletService = _container.Resolve<WalletService>();
            _coroutinesPerformer = _container.Resolve<ICoroutinesPerformer>();
            _playerDataProvider = _container.Resolve<PlayerDataProvider>();

            yield break;
        }

        public override void Run()
        {
            Debug.Log("Старт сцены меню");
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                SceneSwitcherService sceneSwitcherService = _container.Resolve<SceneSwitcherService>();
                ICoroutinesPerformer coroutinePerformer = _container.Resolve<ICoroutinesPerformer>();
                coroutinePerformer.StartPerform(sceneSwitcherService.ProcessSwitchTo(Scenes.Gameplay, new GameplayInputArgs(2)));
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                _walletService.AddCurrency(CurrencyTypes.Gold, 10);
                Debug.Log($"Gold: {_walletService.GetCurrency(CurrencyTypes.Gold).Value}");
            }

            if (Input.GetKeyDown(KeyCode.R))
                if (_walletService.Enough(CurrencyTypes.Gold, 10))
                {
                    _walletService.RemoveCurrency(CurrencyTypes.Gold, 10);
                    Debug.Log($"Gold: {_walletService.GetCurrency(CurrencyTypes.Gold).Value}");
                }

            if (Input.GetKeyDown(KeyCode.S))
                _coroutinesPerformer.StartPerform(_playerDataProvider.Save());
        }
    }
}