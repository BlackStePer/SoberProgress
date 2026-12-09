using PresenterSpace.DTO;

namespace SoberProgress.Domain
{
    /// <summary>
    /// Определяет контракт фасада бизнес-логики для работы с DTO-моделями пользователей,
    /// отслеживания трезвости, управления кодированием и получения статистики.
    /// </summary>
    public interface ISoberService
    {
        /// <summary>
        /// Возникает при успешном завершении операции изменения данных в системе.
        /// </summary>
        event Action<string> ActionSucceeded;

        /// <summary>
        /// Возникает при нарушении бизнес-правил или ошибке валидации входных данных.
        /// </summary>
        event Action<string> ErrorOccurred;

        /// <summary>
        /// Удаляет пользователя из системы по его идентификатору.
        /// </summary>
        /// <param name="id">Уникальный идентификатор пользователя.</param>
        /// <returns><c>true</c>, если пользователь успешно удален; иначе <c>false</c>.</returns>
        bool RemoveUser(int id);

        /// <summary>
        /// Возвращает DTO-модель пользователя по его идентификатору.
        /// </summary>
        /// <param name="id">Уникальный идентификатор пользователя.</param>
        /// <returns>Экземпляр <see cref="AlcoUserDTO"/> или <c>null</c>, если пользователь не найден.</returns>
        AlcoUserDTO ReadUser(int id);

        /// <summary>
        /// Применяет статус кодирования к пользователю по его идентификатору.
        /// </summary>
        /// <param name="id">Уникальный идентификатор пользователя.</param>
        /// <returns><c>true</c>, если кодирование выполнено успешно; иначе <c>false</c>.</returns>
        bool Code(int id);

        /// <summary>
        /// Фиксирует срыв пользователя по его идентификатору, сбрасывая прогресс трезвости.
        /// </summary>
        /// <param name="id">Уникальный идентификатор пользователя.</param>
        void RelapseUser(int id);

        /// <summary>
        /// Формирует отсортированный рейтинг пользователей в виде коллекции DTO.
        /// </summary>
        /// <returns>Коллекция <see cref="AlcoUserDTO"/> для отображения в представлении.</returns>
        IEnumerable<AlcoUserDTO> GetLeaderboard();

        /// <summary>
        /// Собирает общую статистику системы в виде DTO-модели.
        /// </summary>
        /// <returns>Экземпляр <see cref="SystemStatisticsDTO"/>.</returns>
        SystemStatisticsDTO GetSystemStatistics();

        /// <summary>
        /// Регистрирует нового пользователя на основе входной DTO-модели.
        /// </summary>
        /// <param name="userDto">DTO с регистрационными данными.</param>
        void AddUser(CreateAlcoUserDTO userDto);
    }
}