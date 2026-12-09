using SoberProgress.Domain.ModelInterfaces;

namespace SoberProgress.Domain.Services
{
    /// <summary>
    /// Управляет терапевтическими статусами пользователя: кодированием и фиксацией срывов.
    /// </summary>
    public class SobrietyTherapyService
    {
        private readonly ICRUDRepository<AlcoUser> _repository;

        /// <summary>
        /// Возникает при успешном изменении статуса трезвости.
        /// </summary>
        public event Action<string> ActionSucceeded;

        /// <summary>
        /// Возникает при невозможности применить терапевтическое действие.
        /// </summary>
        public event Action<string> ErrorOccurred;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="SobrietyTherapyService"/>.
        /// </summary>
        /// <param name="repository">Репозиторий пользователей.</param>
        public SobrietyTherapyService(ICRUDRepository<AlcoUser> repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Применяет кодировку к пользователю.
        /// </summary>
        /// <param name="user">Экземпляр пользователя.</param>
        /// <returns><c>true</c>, если кодирование прошло успешно; иначе <c>false</c>.</returns>
        public bool Code(AlcoUser user)
        {
            if (user is null)
            {
                ErrorOccurred?.Invoke("Пользователь не найден.");
                return false;
            }

            if (user.IsCoded)
            {
                ErrorOccurred?.Invoke("Пользователь уже находится под кодировкой!");
                return false;
            }

            user.IsCoded = true;
            _repository.Update(user);
            ActionSucceeded?.Invoke($"{user.Name} успешно закодирован!");

            return true;
        }

        /// <summary>
        /// Фиксирует срыв пользователя и обнуляет его прогресс.
        /// </summary>
        /// <param name="id">Идентификатор пользователя.</param>
        public void RelapseUser(int id)
        {
            var user = _repository.ReadById(id);
            if (user == null)
            {
                ErrorOccurred?.Invoke("Пользователь не найден.");
                return;
            }

            user.LastDrinkDate = DateTime.Now;
            user.IsCoded = false;
            _repository.Update(user);

            ActionSucceeded?.Invoke("Счетчик трезвости обнулен. Путь начинается сначала.");
        }
    }
}