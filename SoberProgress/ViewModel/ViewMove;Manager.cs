namespace SoberProgress.ViewModel
{
    /// <summary>
    /// Менеджер для создания моделей представления и координации открытия, закрытия окон и диалогов подтверждения.
    /// </summary>
    public class ViewModelManager
    {
        private readonly Func<MainViewModel> _mainVmFactory;
        private readonly Func<AddUserViewModel> _addUserVmFactory;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="ViewModelManager"/> с указанными фабриками моделей представления.
        /// </summary>
        /// <param name="mainVmFactory">Фабричный делегат для создания главной модели представления <see cref="MainViewModel"/>.</param>
        /// <param name="addUserVmFactory">Фабричный делегат для создания модели представления добавления пользователя <see cref="AddUserViewModel"/>.</param>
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

        /// <summary>
        /// Запускает приложение, создавая главную модель представления и инициируя отображение главного окна.
        /// </summary>
        public void Start()
        {
            var mainVm = _mainVmFactory();
            mainVm.CloseRequested += OnViewModelCloseRequested;
            ShowMainViewRequested?.Invoke(mainVm);
        }

        /// <summary>
        /// Создаёт модель представления для добавления пользователя и инициирует открытие соответствующего диалогового окна.
        /// </summary>
        /// <returns>Экземпляр <see cref="AddUserViewModel"/> с результатами работы диалога.</returns>
        public AddUserViewModel ShowAddUserDialog()
        {
            var addVm = _addUserVmFactory();
            addVm.CloseRequested += OnViewModelCloseRequested;
            ShowAddUserDialogRequested?.Invoke(addVm);
            addVm.CloseRequested -= OnViewModelCloseRequested;
            return addVm;
        }

        /// <summary>
        /// Инициирует запрос подтверждения действия у пользователя через диалоговое окно.
        /// </summary>
        /// <param name="message">Текст сообщения с вопросом для подтверждения.</param>
        /// <param name="title">Заголовок диалогового окна.</param>
        /// <returns><c>true</c>, если пользователь подтвердил действие; иначе <c>false</c>.</returns>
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