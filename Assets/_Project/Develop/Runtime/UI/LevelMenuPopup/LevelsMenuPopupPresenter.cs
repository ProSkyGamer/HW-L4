#region

using System.Collections.Generic;
using Runtime.UI.CommonView;
using Runtime.UI.Core;
using Runtime.Utilities.ConfigsManagement;
using Runtime.Utilities.CoroutinesManagement;

#endregion

namespace Runtime.UI.LevelMenuPopup
{
    public class LevelsMenuPopupPresenter : PopupPresenterBase
    {
        private const string TitleName = "Levels";

        private readonly ConfigsProviderService _configsProviderService;
        private readonly ProjectsPresentersFactory _projectsPresentersFactory;
        private readonly ViewFactory _viewFactory;

        private readonly LevelMenuPopupView _view;
        protected override PopupViewBase PopupView => _view;

        private readonly List<LevelTilePresenter> _levels = new();

        public LevelsMenuPopupPresenter(ICoroutinesPerformer coroutinesPerformer, ConfigsProviderService configsProviderService,
            ProjectsPresentersFactory projectsPresentersFactory, ViewFactory viewFactory, LevelMenuPopupView view) : base(coroutinesPerformer)
        {
            _configsProviderService = configsProviderService;
            _projectsPresentersFactory = projectsPresentersFactory;
            _viewFactory = viewFactory;
            _view = view;
        }

        public override void Initialize()
        {
            base.Initialize();

            _view.SetTitle(TitleName);

            LevelsListConfig levelsListConfig = _configsProviderService.GetConfig<LevelsListConfig>();

            for (int i = 0; i < levelsListConfig.Levels.Count; i++)
            {
                LevelTileView tileView = _viewFactory.CreateView<LevelTileView>(ViewIDs.LevelTileView);

                _view.LevelTilesListView.AddElement(tileView);

                LevelTilePresenter levelTilePresenter = _projectsPresentersFactory.CreateLevelTilePresenter(tileView, i + 1);
                levelTilePresenter.Initialize();

                _levels.Add(levelTilePresenter);
            }
        }

        protected override void OnPreShow()
        {
            base.OnPreShow();

            foreach (LevelTilePresenter levelTilePresenter in _levels)
            {
                levelTilePresenter.Subscribe();
            }
        }

        protected override void OnPreHide()
        {
            base.OnPreHide();

            foreach (LevelTilePresenter levelTilePresenter in _levels)
            {
                levelTilePresenter.Unsubscribe();
            }
        }

        public override void Dispose()
        {
            base.Dispose();

            foreach (LevelTilePresenter levelTilePresenter in _levels)
            {
                _view.LevelTilesListView.RemoveElement(levelTilePresenter.View);
                _viewFactory.ReleaseView(levelTilePresenter.View);

                levelTilePresenter.Dispose();
            }

            _levels.Clear();
        }
    }
}