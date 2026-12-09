using PresenterSpace.DTO;
using SoberProgress.Domain.Services;

namespace SoberProgress.Domain
{
    /// <summary>
    /// Фасад бизнес-логики приложения. Инкапсулирует доменные сервисы,
    /// выполняет маппинг между сущностями <see cref="AlcoUser"/> и <see cref="AlcoUserDTO"/>
    /// и транслирует события выполнения операций.
    /// </summary>
    public class SoberService : ISoberService
    {
        private readonly UserManagementService _userService;
        private readonly SobrietyTherapyService _therapyService;
        private readonly SobrietyAnalyticsService _analyticsService;

        /// <inheritdoc />
        public event Action<string> ActionSucceeded;

        /// <inheritdoc />
        public event Action<string> ErrorOccurred;

        /// <summary>
        /// Инициализирует новый экземпляр фасада <see cref="SoberService"/>.
        /// </summary>
        /// <param name="userService">Сервис управления профилями пользователей.</param>
        /// <param name="therapyService">Сервис терапевтических статусов.</param>
        /// <param name="analyticsService">Сервис аналитики и расчетов трезвости.</param>
        public SoberService(
            UserManagementService userService,
            SobrietyTherapyService therapyService,
            SobrietyAnalyticsService analyticsService)
        {
            _userService = userService;
            _therapyService = therapyService;
            _analyticsService = analyticsService;

            _userService.ActionSucceeded += msg => ActionSucceeded?.Invoke(msg);
            _userService.ErrorOccurred += msg => ErrorOccurred?.Invoke(msg);

            _therapyService.ActionSucceeded += msg => ActionSucceeded?.Invoke(msg);
            _therapyService.ErrorOccurred += msg => ErrorOccurred?.Invoke(msg);
        }

        public bool RemoveUser(int id)
        {
            return _userService.RemoveUser(id);
        }

        public AlcoUserDTO ReadUser(int id)
        {
            var domainUser = _userService.ReadUser(id);
            return domainUser == null ? null : MapToDto(domainUser);
        }

        public bool Code(int id)
        {
            var domainUser = _userService.ReadUser(id);
            return _therapyService.Code(domainUser);
        }

        public void RelapseUser(int id)
        {
            _therapyService.RelapseUser(id);
        }

        public IEnumerable<AlcoUserDTO> GetLeaderboard()
        {
            return _analyticsService.GetLeaderboard()
                .Select(MapToDto)
                .ToList();
        }

        public SystemStatisticsDTO GetSystemStatistics()
        {
            var rawStats = _analyticsService.GetSystemStatistics();
            return new SystemStatisticsDTO
            {
                AvgDaysSober = rawStats.avgDays,
                TotalUsers = rawStats.totalUsers,
                CodedCount = rawStats.codedCount,
                CodedPercentage = rawStats.codedPercentage
            };
        }

        /// <summary>
        /// Преобразует доменную сущность <see cref="AlcoUser"/> в DTO-модель <see cref="AlcoUserDTO"/>.
        /// </summary>
        /// <param name="user">Доменный объект пользователя.</param>
        /// <returns>Заполненный экземпляр <see cref="AlcoUserDTO"/>.</returns>
        private AlcoUserDTO MapToDto(AlcoUser user)
        {
            return new AlcoUserDTO
            {
                Id = user.Id,
                FullName = $"{user.Surname} {user.Name} {user.Patronymic}".Trim(),
                DaysSober = _analyticsService.GetDaysSoberCount(user),
                Method = user.IsCoded ? "Закодирован" : "Самостоятельно",
                SoberRank = _analyticsService.GetSoberStatus(user),
                IsCoded = user.IsCoded
            };
        }

        public void AddUser(CreateAlcoUserDTO userDto)
        {
            _userService.AddUser(userDto.Name, userDto.Surname, userDto.Patronymic, userDto.LastDrinkDate);
        }
    }
}