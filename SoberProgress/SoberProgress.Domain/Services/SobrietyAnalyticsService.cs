using SoberProgress.Domain.ModelInterfaces;

namespace SoberProgress.Domain.Services
{
    /// <summary>
    /// Выполняет расчеты дней трезвости, присвоение рангов, формирование рейтинга и общей статистики.
    /// </summary>
    public class SobrietyAnalyticsService
    {
        private readonly ICRUDRepository<AlcoUser> _repository;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="SobrietyAnalyticsService"/>.
        /// </summary>
        /// <param name="repository">Репозиторий пользователей.</param>
        public SobrietyAnalyticsService(ICRUDRepository<AlcoUser> repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Вычисляет количество полных дней трезвости.
        /// </summary>
        /// <param name="user">Экземпляр пользователя.</param>
        /// <returns>Количество дней трезвости.</returns>
        public int GetDaysSoberCount(AlcoUser user)
        {
            if (user.LastDrinkDate == null) return 0;

            int days = (DateTime.Now.Date - user.LastDrinkDate.Value.Date).Days;
            return days < 0 ? 0 : days;
        }

        /// <summary>
        /// Определяет психологический ранг трезвости.
        /// </summary>
        /// <param name="user">Экземпляр пользователя.</param>
        /// <returns>Название ранга трезвости.</returns>
        public string GetSoberStatus(AlcoUser user)
        {
            int days = GetDaysSoberCount(user);

            if (days == 0) return "Критическая фаза";
            if (days < 7) return "Детоксикация";
            if (days < 30) return "Первые шаги";
            if (days < 90) return "Уверенный подъем";
            if (days < 365) return "Стабильная трезвость";
            return "Трезвый мудрец";
        }

        /// <summary>
        /// Формирует отсортированный список лидеров трезвости.
        /// </summary>
        /// <returns>Отсортированная коллекция объектов <see cref="AlcoUser"/>.</returns>
        public IEnumerable<AlcoUser> GetLeaderboard()
        {
            return _repository.ReadAll()
                .OrderByDescending(user => GetDaysSoberCount(user))
                .ThenByDescending(user => user.IsCoded);
        }

        /// <summary>
        /// Собирает сводную статистику по системе.
        /// </summary>
        /// <returns>Кортеж со статистическими показателями.</returns>
        public (double avgDays, int totalUsers, int codedCount, double codedPercentage) GetSystemStatistics()
        {
            var users = _repository.ReadAll().ToList();
            if (!users.Any()) return (0, 0, 0, 0);

            int total = users.Count;
            int coded = users.Count(u => u.IsCoded);
            double avgDays = users.Average(u => GetDaysSoberCount(u));
            double percentage = ((double)coded / total) * 100;

            return (Math.Round(avgDays, 1), total, coded, Math.Round(percentage, 1));
        }
    }
}