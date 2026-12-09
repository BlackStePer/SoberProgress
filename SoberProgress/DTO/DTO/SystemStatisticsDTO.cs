using DTO;

namespace SoberProgress.DTO
{
    public class SystemStatisticsDTO : BaseDTO
    {
        private int _totalUsers;
        private int _codedUsersCount;
        private double _averageSoberDays;
        private double _totalRelapses;
        private string _topChampionName = string.Empty;
        private int _topChampionDays;

        public int TotalUsers
        {
            get => _totalUsers;
            set => SetProperty(ref _totalUsers, value);
        }

        public int CodedCount
        {
            get => _codedUsersCount;
            set => SetProperty(ref _codedUsersCount, value);
        }

        public double AvgDaysSober
        {
            get => _averageSoberDays;
            set => SetProperty(ref _averageSoberDays, value);
        }

        public double CodedPercentage
        {
            get => _totalRelapses;
            set => SetProperty(ref _totalRelapses, value);
        }

        public string TopChampionName
        {
            get => _topChampionName;
            set => SetProperty(ref _topChampionName, value);
        }

        public int TopChampionDays
        {
            get => _topChampionDays;
            set => SetProperty(ref _topChampionDays, value);
        }
    }
}