using PresenterSpace.DTO;
using SoberProgress.Domain;

namespace PresenterSpace
{
    /// <summary>
    /// Класс презентера, связывающий представление и фасад бизнес-логики через DTO-модели.
    /// </summary>
    public class Presenter
    {
        private readonly ISoberService _service;
        private readonly IView _view;

        /// <summary>
        /// Инициализирует новый экземпляр презентера и подписывается на события представления и модели.
        /// </summary>
        /// <param name="service">Фасад бизнес-логики.</param>
        /// <param name="view">Интерфейс представления.</param>
        public Presenter(ISoberService service, IView view)
        {
            _service = service;
            _view = view;

            _view.AddUserRequested += OnAddUser;
            _view.CodeUserRequested += OnCodeUser;
            _view.RelapseUserRequested += OnRelapseUser;
            _view.DeleteUserRequested += OnDeleteUser;

            _service.ActionSucceeded += OnServiceSuccess;
            _service.ErrorOccurred += OnServiceError;
        }

        /// <summary>
        /// Загружает начальные данные и запускает цикл работы представления.
        /// </summary>
        public void Launch()
        {
            UpdateDataOnUi();
            _view.Run();
        }

        /// <summary>
        /// Запрашивает готовые DTO у сервиса и передает их в представление.
        /// </summary>
        private void UpdateDataOnUi()
        {
            var leaderboardDto = _service.GetLeaderboard();
            var statsDto = _service.GetSystemStatistics();

            _view.DisplayLeaderboard(leaderboardDto);
            _view.DisplayStatistics(statsDto);
        }

        /// <summary>
        /// Обрабатывает успешное выполнение операции в модели.
        /// </summary>
        /// <param name="message">Текст уведомления.</param>
        private void OnServiceSuccess(string message)
        {
            _view.ClearInputFields();
            UpdateDataOnUi();
            _view.ShowMessage(message, isError: false);
        }

        /// <summary>
        /// Обрабатывает ошибку валидации или бизнес-правил из модели.
        /// </summary>
        /// <param name="message">Текст ошибки.</param>
        private void OnServiceError(string message)
        {
            _view.ShowMessage(message, isError: true);
        }

               /// <summary>
        /// Передает DTO с данными нового пользователя из представления в сервис.
        /// </summary>
        private void OnAddUser()
        {
            _service.AddUser(_view.NewUserInput);
        }

        /// <summary>
        /// Передает идентификатор выбранного пользователя в сервис для кодирования.
        /// </summary>
        private void OnCodeUser()
        {
            if (_view.SelectedUserId is int id)
            {
                _service.Code(id);
            }
        }

        /// <summary>
        /// Запрашивает подтверждение срыва и передает идентификатор пользователя в сервис.
        /// </summary>
        private void OnRelapseUser()
        {
            if (_view.SelectedUserId is int id)
            {
                var userDto = _service.ReadUser(id);
                if (userDto != null && _view.ConfirmAction($"Вы уверены, что хотите зафиксировать срыв для {userDto.FullName}?"))
                {
                    _service.RelapseUser(id);
                }
            }
        }

        /// <summary>
        /// Запрашивает подтверждение удаления и передает идентификатор пользователя в сервис.
        /// </summary>
        private void OnDeleteUser()
        {
            if (_view.SelectedUserId is int id && _view.ConfirmAction("Удалить пользователя из системы трезвости?"))
            {
                _service.RemoveUser(id);
            }
        }
    }
}