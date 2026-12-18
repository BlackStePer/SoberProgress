using SoberProgress.Domain;
using SoberProgress.DTO;
using SoberProgress.ViewModel.Commands;
using System;

namespace SoberProgress.ViewModel
{
    /// <summary>
    /// Модель представления для окна добавления нового пользователя.
    /// </summary>
    public class AddUserViewModel : BaseViewModel
    {
        private readonly ISoberService _service;
        private CreateAlcoUserDTO _newUser = new CreateAlcoUserDTO();
        private string _errorMessage = string.Empty;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="AddUserViewModel"/> и настраивает команды сохранения и отмены.
        /// </summary>
        /// <param name="service">Сервис для управления данными и бизнес-логикой пользователей.</param>
        public AddUserViewModel(ISoberService service)
        {
            _service = service;
            SaveCommand = new RelayCommand(Save);
            CancelCommand = new RelayCommand(RequestClose);
        }

        public CreateAlcoUserDTO NewUser
        {
            get => _newUser;
            set => SetProperty(ref _newUser, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public bool IsSaved { get; private set; }

        public RelayCommand SaveCommand { get; }
        public RelayCommand CancelCommand { get; }

        private void Save()
        {
            ErrorMessage = string.Empty;
            bool hasError = false;

            void OnError(string msg)
            {
                ErrorMessage = msg;
                hasError = true;
            }

            _service.ErrorOccurred += OnError;
            try
            {
                NewUser.LastDrinkDate = DateTime.Now.Date.AddDays(-Math.Max(0, NewUser.InitialSoberDays));
                _service.AddUser(NewUser);

                if (!hasError)
                {
                    IsSaved = true;
                    RequestClose();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
            finally
            {
                _service.ErrorOccurred -= OnError;
            }
        }
    }
}