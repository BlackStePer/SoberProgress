using SoberProgress.DTO;

namespace PresenterSpace
{
    /// <summary>
    /// Интерфейс представления.
    /// </summary>
    public interface IView
    {
        event Action AddUserRequested;
        event Action CodeUserRequested;
        event Action RelapseUserRequested;
        event Action DeleteUserRequested;

        /// <summary>
        /// Возвращает заполненную DTO-модель с данными нового пользователя из полей ввода.
        /// </summary>
        CreateAlcoUserDTO NewUserInput { get; }

        /// <summary>
        /// Возвращает идентификатор выбранного в интерфейсе пользователя.
        /// </summary>
        int? SelectedUserId { get; }

        /// <summary>
        /// Отображает таблицу лидеров с актуальными данными пользователей.
        /// </summary>
        /// <param name="leaderboard">Коллекция DTO-моделей пользователей для вывода.</param>
        void DisplayLeaderboard(IEnumerable<AlcoUserDTO> leaderboard);

        /// <summary>
        /// Отображает общую статистику системы в интерфейсе.
        /// </summary>
        /// <param name="stats">DTO-модель со сводными статистическими данными.</param>
        void DisplayStatistics(SystemStatisticsDTO stats);

        /// <summary>
        /// Выводит информационное сообщение или уведомление об ошибке для пользователя.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        /// <param name="isError">Флаг, указывающий, является ли сообщение ошибкой.</param>
        void ShowMessage(string message, bool isError = false);

        /// <summary>
        /// Запрашивает у пользователя подтверждение перед выполнением критического действия.
        /// </summary>
        /// <param name="message">Текст вопроса для подтверждения.</param>
        /// <returns><c>true</c>, если действие подтверждено; иначе <c>false</c>.</returns>
        bool ConfirmAction(string message);

        /// <summary>
        /// Очищает поля ввода данных нового пользователя.
        /// </summary>
        void ClearInputFields();

        /// <summary>
        /// Запускает главный цикл работы или отображение пользовательского интерфейса.
        /// </summary>
        void Run();
    }
}