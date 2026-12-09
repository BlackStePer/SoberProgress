using SoberProgress.ViewModel;
using System.Windows;
using WPF.Views;

namespace WPF
{
    public class ViewManager
    {
        private readonly ViewModelManager _vmManager;
        private readonly Func<MainWindow> _mainWindowFactory;
        private readonly Func<AddUserWindow> _addUserWindowFactory;
        private readonly Dictionary<BaseViewModel, Window> _vVmComparator = new Dictionary<BaseViewModel, Window>();

        public ViewManager(
            ViewModelManager vmManager,
            Func<MainWindow> mainWindowFactory,
            Func<AddUserWindow> addUserWindowFactory)
        {
            _vmManager = vmManager;
            _mainWindowFactory = mainWindowFactory;
            _addUserWindowFactory = addUserWindowFactory;

            _vmManager.ShowMainViewRequested += OnShowMainViewRequested;
            _vmManager.ShowAddUserDialogRequested += OnShowAddUserDialogRequested;
            _vmManager.CloseViewRequested += OnCloseViewRequested;
            _vmManager.ConfirmationRequested += OnConfirmationRequested;
        }

        public void Run()
        {
            _vmManager.Start();
        }

        private void OnShowMainViewRequested(MainViewModel viewModel)
        {
            var window = _mainWindowFactory();
            window.DataContext = viewModel;
            _vVmComparator[viewModel] = window;
            window.Closed += (s, e) => _vVmComparator.Remove(viewModel);
            window.Show();
        }

        private void OnShowAddUserDialogRequested(AddUserViewModel viewModel)
        {
            var dialog = _addUserWindowFactory();
            dialog.DataContext = viewModel;
            _vVmComparator[viewModel] = dialog;

            foreach (var view in _vVmComparator.Values)
            {
                if (view is MainWindow mainWin && mainWin.IsVisible)
                {
                    dialog.Owner = mainWin;
                    break;
                }
            }

            dialog.Closed += (s, e) => _vVmComparator.Remove(viewModel);
            dialog.ShowDialog();
        }

        private void OnCloseViewRequested(BaseViewModel viewModel)
        {
            if (_vVmComparator.TryGetValue(viewModel, out var view))
            {
                view.Close();
            }
        }

        private bool OnConfirmationRequested(string message, string title)
        {
            var result = MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question);
            return result == MessageBoxResult.Yes;
        }
    }
}