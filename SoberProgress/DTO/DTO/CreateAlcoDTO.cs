using DTO;

namespace SoberProgress.DTO
{
    public class CreateAlcoUserDTO : BaseDTO
    {
        private string _name = string.Empty;
        private string _surname = string.Empty;
        private string _patronimic = string.Empty;

        private int _initialSoberDays;
        private bool _isCoded;

        private DateTime? _lastDrinkDate = new DateTime(0);

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }
        public string Surname
        {
            get => _surname;
            set => SetProperty(ref _surname, value);
        }
        public string Patronymic
        {
            get => _patronimic;
            set => SetProperty(ref _patronimic, value);
        }

        public int InitialSoberDays
        {
            get => _initialSoberDays;
            set => SetProperty(ref _initialSoberDays, value);
        }

        public bool IsCoded
        {
            get => _isCoded;
            set => SetProperty(ref _isCoded, value);
        }

        public DateTime? LastDrinkDate
        {
            get => _lastDrinkDate;
            set => SetProperty(ref _lastDrinkDate, value);
        }
    }
}