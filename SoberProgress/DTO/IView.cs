using PresenterSpace.DTO;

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

        void DisplayLeaderboard(IEnumerable<AlcoUserDTO> leaderboard);
        void DisplayStatistics(SystemStatisticsDTO stats);
        void ShowMessage(string message, bool isError = false);
        bool ConfirmAction(string message);
        void ClearInputFields();
        void Run();
    }
}