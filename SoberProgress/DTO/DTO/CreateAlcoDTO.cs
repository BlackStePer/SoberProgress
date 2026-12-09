namespace PresenterSpace.DTO
{
    /// <summary>
    /// Модель передачи данных для регистрации нового пользователя.
    /// </summary>
    public class CreateAlcoUserDTO
    {
        /// <summary>
        /// Имя пользователя.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Фамилия пользователя.
        /// </summary>
        public string Surname { get; set; }

        /// <summary>
        /// Отчество пользователя.
        /// </summary>
        public string Patronymic { get; set; }

        /// <summary>
        /// Дата последнего употребления алкоголя.
        /// </summary>
        public DateTime? LastDrinkDate { get; set; }
    }
}