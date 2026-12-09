using SoberProgress.Domain.ModelInterfaces;

namespace SoberProgress.Domain.Services
{
    /// <summary>
    /// Отвечает за регистрацию, валидацию, поиск, изменение и удаление пользователей.
    /// </summary>
    public class UserManagementService
    {
        private readonly ICRUDRepository<AlcoUser> _repository;

        /// <summary>
        /// Возникает при успешном выполнении операции над профилем пользователя.
        /// </summary>
        public event Action<string> ActionSucceeded;

        /// <summary>
        /// Возникает при ошибке валидации или отсутствии пользователя.
        /// </summary>
        public event Action<string> ErrorOccurred;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="UserManagementService"/>.
        /// </summary>
        /// <param name="repository">Репозиторий пользователей.</param>
        public UserManagementService(ICRUDRepository<AlcoUser> repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Валидирует входные данные и создает нового пользователя.
        /// </summary>
        /// <param name="name">Имя пользователя.</param>
        /// <param name="surname">Фамилия пользователя.</param>
        /// <param name="patronymic">Отчество пользователя.</param>
        /// <param name="lastDrinkDate">Дата последнего употребления алкоголя.</param>
        public void AddUser(string name, string surname, string patronymic, DateTime? lastDrinkDate)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(surname))
            {
                ErrorOccurred?.Invoke("Имя и Фамилия обязательны для заполнения!");
                return;
            }

            var newUser = new AlcoUser(name.Trim(), surname.Trim(), patronymic?.Trim())
            {
                RegistryDate = DateTime.Now,
                LastDrinkDate = lastDrinkDate,
                IsCoded = false
            };

            _repository.Create(newUser);
            ActionSucceeded?.Invoke("Пользователь успешно добавлен в систему!");
        }

        /// <summary>
        /// Удаляет пользователя по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор пользователя.</param>
        /// <returns><c>true</c>, если удаление выполнено; иначе <c>false</c>.</returns>
        public bool RemoveUser(int id)
        {
            var user = _repository.ReadById(id);
            if (user == null)
            {
                ErrorOccurred?.Invoke("Не удалось найти или удалить пользователя.");
                return false;
            }

            _repository.Delete(id);
            ActionSucceeded?.Invoke("Пользователь успешно удален.");
            return true;
        }

        /// <summary>
        /// Возвращает пользователя по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор пользователя.</param>
        /// <returns>Экземпляр <see cref="AlcoUser"/> или <c>null</c>.</returns>
        public AlcoUser ReadUser(int id) => _repository.ReadById(id);

        /// <summary>
        /// Обновляет данные пользователя.
        /// </summary>
        /// <param name="user">Объект пользователя.</param>
        /// <returns><c>true</c>, если обновление выполнено; иначе <c>false</c>.</returns>
        public bool ChangeUser(AlcoUser user)
        {
            if (user == null) return false;
            _repository.Update(user);
            return true;
        }

        /// <summary>
        /// Возвращает всех пользователей из репозитория.
        /// </summary>
        /// <returns>Коллекция объектов <see cref="AlcoUser"/>.</returns>
        public IEnumerable<AlcoUser> GetAllUsers() => _repository.ReadAll();
    }
}