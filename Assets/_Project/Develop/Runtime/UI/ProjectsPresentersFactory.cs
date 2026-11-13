#region

using Runtime.Configs.Meta;
using Runtime.Infrastructure.DI;
using Runtime.Meta.Features.Wallet;
using Runtime.Meta.LevelProgression;
using Runtime.UI.CommonView;
using Runtime.UI.Core;
using Runtime.UI.Core.TestPopup;
using Runtime.UI.LevelMenuPopup;
using Runtime.UI.Wallet;
using Runtime.Utilities.ConfigsManagement;
using Runtime.Utilities.CoroutinesManagement;
using Runtime.Utilities.Reactive;
using Runtime.Utilities.SceneManagement;

#endregion

namespace Runtime.UI
{
    public class ProjectsPresentersFactory
    {
        private readonly DIContainer _container;

        public ProjectsPresentersFactory(DIContainer container)
        {
            _container = container;
        }

        public CurrencyPresenter CreateCurrencyPresenter(IconTextView view, IReadonlyVariable<int> currency, CurrencyTypes currencyType)
        {
            return new CurrencyPresenter(currency, currencyType, _container.Resolve<ConfigsProviderService>().GetConfig<CurrencyIconConfig>(), view);
        }

        public WalletPresenter CreateWalletPresenter(IconTextListView view)
        {
            return new WalletPresenter(_container.Resolve<WalletService>(), this, _container.Resolve<ViewFactory>(), view);
        }

        public TestPopupPresenter CreateTestPopupPresenter(TestPopupView view)
        {
            return new TestPopupPresenter(_container.Resolve<ICoroutinesPerformer>(), view);
        }

        public LevelTilePresenter CreateLevelTilePresenter(LevelTileView view, int levelNumber)
        {
            return new LevelTilePresenter(_container.Resolve<LevelsProgressionService>(), _container.Resolve<SceneSwitcherService>(),
                _container.Resolve<ICoroutinesPerformer>(), levelNumber, view);
        }

        public LevelsMenuPopupPresenter CreateLevelsMenuPopupPresenter(LevelMenuPopupView view)
        {
            return new LevelsMenuPopupPresenter(_container.Resolve<ICoroutinesPerformer>(), _container.Resolve<ConfigsProviderService>(),
                _container.Resolve<ProjectsPresentersFactory>(), _container.Resolve<ViewFactory>(), view);
        }
    }
}