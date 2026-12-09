
namespace SoberProgress.ViewModel
{
    public class ViewModelManager
    {
        private readonly Func<MainViewModel> _mainVmFactory;
        private readonly Func<AddUserViewModel> _addUserVmFactory;

        public ViewModelManager(
            Func<MainViewModel> mainVmFactory,
            Func<AddUserViewModel> addUserVmFactory)
        {
            _mainVmFactory = mainVmFactory;
            _addUserVmFactory = addUserVmFactory;
        }

        public event Action<MainViewModel>? ShowMainViewRequested;
        public event Action<AddUserViewModel>? ShowAddUserDialogRequested;
        public event Action<BaseViewModel>? CloseViewRequested;
        public event Func<string, string, bool>? ConfirmationRequested;

        public void Start()
        {
            var mainVm = _mainVmFactory();
            mainVm.CloseRequested += OnViewModelCloseRequested;
            ShowMainViewRequested?.Invoke(mainVm);
        }

        public AddUserViewModel ShowAddUserDialog()
        {
            var addVm = _addUserVmFactory();
            addVm.CloseRequested += OnViewModelCloseRequested;
            ShowAddUserDialogRequested?.Invoke(addVm);
            addVm.CloseRequested -= OnViewModelCloseRequested;
            return addVm;
        }

        public bool RequestConfirmation(string message, string title)
        {
            return ConfirmationRequested?.Invoke(message, title) ?? false;
        }

        private void OnViewModelCloseRequested(BaseViewModel vm)
        {
            vm.CloseRequested -= OnViewModelCloseRequested;
            CloseViewRequested?.Invoke(vm);
        }
    }
}