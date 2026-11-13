#region

using Runtime.Utilities.CoroutinesManagement;

#endregion

namespace Runtime.UI.Core.TestPopup
{
    public class TestPopupPresenter : PopupPresenterBase
    {
        private readonly TestPopupView _view;

        protected override PopupViewBase PopupView => _view;

        public TestPopupPresenter(ICoroutinesPerformer coroutinesPerformer, TestPopupView view) : base(coroutinesPerformer)
        {
            _view = view;
        }

        public override void Initialize()
        {
            base.Initialize();

            _view.SetText("TESTING");
        }
    }
}