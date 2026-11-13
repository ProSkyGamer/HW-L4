#region

using Runtime.Meta.LevelProgression;
using Runtime.UI.Core;
using Runtime.Utilities.CoroutinesManagement;
using Runtime.Utilities.SceneManagement;
using UnityEngine;

#endregion

namespace Runtime.UI.LevelMenuPopup
{
    public class LevelTilePresenter : ISubscribePresenter
    {
        private readonly LevelsProgressionService _levelsProgressionService;
        private readonly SceneSwitcherService _sceneSwitcherService;
        private readonly ICoroutinesPerformer _coroutinesPerformer;

        private readonly int _levelNumber;

        public LevelTileView View { get; }

        public LevelTilePresenter(LevelsProgressionService levelsProgressionService, SceneSwitcherService sceneSwitcherService,
            ICoroutinesPerformer coroutinesPerformer, int levelNumber, LevelTileView view)
        {
            _levelsProgressionService = levelsProgressionService;
            _sceneSwitcherService = sceneSwitcherService;
            _coroutinesPerformer = coroutinesPerformer;
            _levelNumber = levelNumber;
            View = view;
        }

        public void Initialize()
        {
            View.SetLevel(_levelNumber.ToString());

            if (_levelsProgressionService.CanPlay(_levelNumber))
            {
                if (_levelsProgressionService.IsLeveLCompleted(_levelNumber))
                    View.SetComplete();
                else
                    View.SetActive();
            }
            else
            {
                View.SetBlock();
            }
        }

        public void Subscribe()
        {
            View.Clicked += OnViewClicked;
        }

        private void OnViewClicked()
        {
            if (_levelsProgressionService.CanPlay(_levelNumber) == false)
            {
                Debug.Log("Уровень заблокирован!");

                return;
            }

            _coroutinesPerformer.StartPerform(_sceneSwitcherService.ProcessSwitchTo(Scenes.Gameplay, new GameplayInputArgs(_levelNumber)));
        }

        public void Dispose()
        {
            View.Clicked -= OnViewClicked;
        }

        public void Unsubscribe()
        {
            View.Clicked -= OnViewClicked;
        }
    }
}