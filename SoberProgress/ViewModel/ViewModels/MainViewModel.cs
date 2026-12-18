using SoberProgress.Domain;
using SoberProgress.DTO;
using SoberProgress.ViewModel.Commands;
using System;
using System.ComponentModel;
using System.Linq;

namespace SoberProgress.ViewModel
{
    /// <summary>
    /// Главная модель представления, управляющая списком пользователей, общей статистикой и основными командами приложения.
    /// </summary>
    public class MainViewModel : BaseViewModel
    {
        private readonly ISoberService _service;
        private readonly ViewModelManager _vmManager;

        private BindingList<AlcoUserDTO> _leaderboard = new BindingList<AlcoUserDTO>();
        private AlcoUserDTO? _selectedUser;
        private SystemStatisticsDTO _statistics = new SystemStatisticsDTO();
        private string _statusMessage = "Система готова к работе.";

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="MainViewModel"/>, настраивает подписки на события сервиса и команды интерфейса.
        /// </summary>
        /// <param name="service">Сервис для работы с данными пользователей и статистикой.</param>
        /// <param name="vmManager">Менеджер для управления диалоговыми окнами и запросами подтверждения.</param>
        public MainViewModel(ISoberService service, ViewModelManager vmManager)
        {
            _service = service;
            _vmManager = vmManager;

            _service.ErrorOccurred += msg => StatusMessage = $"Ошибка: {msg}";
            _service.ActionSucceeded += msg => StatusMessage = msg;

            OpenAddUserCommand = new RelayCommand(OpenAddUser);
            CodeUserCommand = new RelayCommand(CodeSelectedUser, () => SelectedUser != null);
            RelapseUserCommand = new RelayCommand(RelapseSelectedUser, () => SelectedUser != null);
            DeleteUserCommand = new RelayCommand(DeleteSelectedUser, () => SelectedUser != null);
            RefreshCommand = new RelayCommand(LoadData);

            LoadData();
        }

        public BindingList<AlcoUserDTO> Leaderboard
        {
            get => _leaderboard;
            set => SetProperty(ref _leaderboard, value);
        }

        public AlcoUserDTO? SelectedUser
        {
            get => _selectedUser;
            set
            {
                if (SetProperty(ref _selectedUser, value))
                {
                    CodeUserCommand.RaiseCanExecuteChanged();
                    RelapseUserCommand.RaiseCanExecuteChanged();
                    DeleteUserCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public SystemStatisticsDTO Statistics
        {
            get => _statistics;
            set => SetProperty(ref _statistics, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public RelayCommand OpenAddUserCommand { get; }
        public RelayCommand CodeUserCommand { get; }
        public RelayCommand RelapseUserCommand { get; }
        public RelayCommand DeleteUserCommand { get; }
        public RelayCommand RefreshCommand { get; }

        /// <summary>
        /// Загружает актуальный список лидеров и сводную статистику системы из сервиса.
        /// </summary>
        public void LoadData()
        {
            try
            {
                var users = _service.GetLeaderboard().ToList();
                Leaderboard = new BindingList<AlcoUserDTO>(users);
                Statistics = _service.GetSystemStatistics();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка загрузки: {ex.Message}";
            }
        }

        private void OpenAddUser()
        {
            var addVm = _vmManager.ShowAddUserDialog();
            if (addVm.IsSaved)
            {
                LoadData();
            }
        }

        private void CodeSelectedUser()
        {
            if (SelectedUser == null) return;

            try
            {
                _service.Code(SelectedUser.Id);
                LoadData();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка: {ex.Message}";
            }
        }

        private void RelapseSelectedUser()
        {
            if (SelectedUser == null) return;

            if (!_vmManager.RequestConfirmation(
                $"Зафиксировать срыв для {SelectedUser.FullName}? Счётчик дней обнулится.",
                "Подтверждение срыва"))
            {
                return;
            }

            try
            {
                _service.RelapseUser(SelectedUser.Id);
                LoadData();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка: {ex.Message}";
            }
        }

        private void DeleteSelectedUser()
        {
            if (SelectedUser == null) return;

            if (!_vmManager.RequestConfirmation(
                $"Удалить профиль пользователя {SelectedUser.FullName}?",
                "Удаление профиля"))
            {
                return;
            }

            try
            {
                _service.RemoveUser(SelectedUser.Id);
                LoadData();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка: {ex.Message}";
            }
        }
    }
}