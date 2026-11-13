#region

using System;
using System.Collections.Generic;
using Runtime.Infrastructure.DI;
using Runtime.Meta.Features.Wallet;
using Runtime.Meta.LevelProgression;
using Runtime.UI;
using Runtime.UI.Core;
using Runtime.Utilities.AssetsManager;
using Runtime.Utilities.ConfigsManagement;
using Runtime.Utilities.CoroutinesManagement;
using Runtime.Utilities.DataManager;
using Runtime.Utilities.DataManager.DataProviders;
using Runtime.Utilities.DataManager.DataRepository;
using Runtime.Utilities.DataManager.KeysStorage;
using Runtime.Utilities.DataManager.Serializers;
using Runtime.Utilities.LoadingScreen;
using Runtime.Utilities.Reactive;
using Runtime.Utilities.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

#endregion

namespace Runtime.Infrastructure.EntryPoint
{
    public class ProjectContextRegistrations
    {
        public static void Process(DIContainer container)
        {
            container.RegisterAsSingle<ICoroutinesPerformer>(CreateCoroutinesPerformer);
            container.RegisterAsSingle(CreateResourcesAssetsLoader);
            container.RegisterAsSingle(CreateConfigsProviderService);
            container.RegisterAsSingle(CreateSceneLoaderService);
            container.RegisterAsSingle<ILoadingScreen>(CreateStandartLoadingScreen);
            container.RegisterAsSingle(CreateSceneSwitcherService);
            container.RegisterAsSingle(CreateWalletService).NonLazy();
            container.RegisterAsSingle(CreateProjectsPresentersFactory);

            container.RegisterAsSingle<IDataSerializer>(CreateJsonSerializer);
            container.RegisterAsSingle<IDataKeysStorage>(CreateMapDataKeysStorage);
            container.RegisterAsSingle<IDataRepository>(CreateLocalFileDataRepository);
            container.RegisterAsSingle<ISaveLoadService>(CreateSaveLoadService);
            container.RegisterAsSingle(CreateLevelsProgressionService).NonLazy();

            container.RegisterAsSingle(CreatePlayerDataProvider);
            container.RegisterAsSingle(CreateViewFactory);
        }

        private static ConfigsProviderService CreateConfigsProviderService(DIContainer c)
        {
            ResourcesAssetsLoader resourcesAssetsLoader = c.Resolve<ResourcesAssetsLoader>();
            ResourcesConfigsLoader resourcesConfigsLoader = new(resourcesAssetsLoader);

            return new ConfigsProviderService(resourcesConfigsLoader);
        }

        private static SceneLoaderService CreateSceneLoaderService(DIContainer c)
        {
            return new SceneLoaderService();
        }

        private static ResourcesAssetsLoader CreateResourcesAssetsLoader(DIContainer c)
        {
            return new ResourcesAssetsLoader();
        }

        private static LevelsProgressionService CreateLevelsProgressionService(DIContainer c)
        {
            return new LevelsProgressionService(c.Resolve<PlayerDataProvider>());
        }

        private static CoroutinesPerformer CreateCoroutinesPerformer(DIContainer c)
        {
            ResourcesAssetsLoader resourcesAssetsLoader = c.Resolve<ResourcesAssetsLoader>();
            CoroutinesPerformer coroutinesPerformerPrefab = resourcesAssetsLoader.Load<CoroutinesPerformer>("Utilities/CoroutinesPerformer");
            CoroutinesPerformer coroutinesPerformer = Object.Instantiate(coroutinesPerformerPrefab);

            return coroutinesPerformer;
        }

        private static StandartLoadingScreen CreateStandartLoadingScreen(DIContainer c)
        {
            ResourcesAssetsLoader resourcesAssetsLoader = c.Resolve<ResourcesAssetsLoader>();
            StandartLoadingScreen standartLoadingScreenPrefab = resourcesAssetsLoader.Load<StandartLoadingScreen>("Utilities/LoadingScreen");
            StandartLoadingScreen loadingScreen = Object.Instantiate(standartLoadingScreenPrefab);

            return loadingScreen;
        }

        private static SceneSwitcherService CreateSceneSwitcherService(DIContainer c)
        {
            SceneLoaderService sceneLoader = c.Resolve<SceneLoaderService>();
            ILoadingScreen loadingScreen = c.Resolve<ILoadingScreen>();
            SceneSwitcherService sceneSwitcherService = new(sceneLoader, loadingScreen, c);

            return sceneSwitcherService;
        }

        private static WalletService CreateWalletService(DIContainer c)
        {
            Dictionary<CurrencyTypes, ReactiveVariable<int>> currencies = new();

            foreach (CurrencyTypes currencyTypes in Enum.GetValues(typeof(CurrencyTypes)))
            {
                currencies[currencyTypes] = new ReactiveVariable<int>();
            }

            PlayerDataProvider playerDataProvider = c.Resolve<PlayerDataProvider>();

            return new WalletService(currencies, playerDataProvider);
        }

        private static JsonSerializer CreateJsonSerializer(DIContainer c)
        {
            JsonSerializer serializer = new();

            return serializer;
        }

        private static MapDataKeysStorage CreateMapDataKeysStorage(DIContainer c)
        {
            MapDataKeysStorage mapDataKeysStorage = new();

            return mapDataKeysStorage;
        }

        private static LocalFileDataRepository CreateLocalFileDataRepository(DIContainer c)
        {
            string saveFolderPath = Application.isEditor ? Application.dataPath : Application.persistentDataPath;

            LocalFileDataRepository localFileDataRepository = new(saveFolderPath, "json");

            return localFileDataRepository;
        }

        private static SaveLoadService CreateSaveLoadService(DIContainer c)
        {
            IDataSerializer dataSerializer = c.Resolve<IDataSerializer>();
            IDataKeysStorage dataKeysStorage = c.Resolve<IDataKeysStorage>();
            IDataRepository dataRepository = c.Resolve<IDataRepository>();

            SaveLoadService saveLoadService = new(dataSerializer, dataKeysStorage, dataRepository);

            return saveLoadService;
        }

        private static PlayerDataProvider CreatePlayerDataProvider(DIContainer c)
        {
            ISaveLoadService saveLoadService = c.Resolve<ISaveLoadService>();
            ConfigsProviderService configsProviderService = c.Resolve<ConfigsProviderService>();

            PlayerDataProvider playerDataProvider = new(saveLoadService, configsProviderService);

            return playerDataProvider;
        }

        private static ProjectsPresentersFactory CreateProjectsPresentersFactory(DIContainer c)
        {
            return new ProjectsPresentersFactory(c);
        }

        private static ViewFactory CreateViewFactory(DIContainer c)
        {
            return new ViewFactory(c.Resolve<ResourcesAssetsLoader>());
        }
    }
}