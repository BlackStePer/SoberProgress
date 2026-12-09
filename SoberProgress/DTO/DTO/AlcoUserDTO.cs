using DTO;
using System;

namespace SoberProgress.DTO
{
    public class AlcoUserDTO : BaseDTO
    {
        private int _id;
        private string _name = string.Empty;
        private int _soberDays;
        private int _relapseCount;
        private bool _isCoded;
        private string _statusText = string.Empty;
        private string _rank;

        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        public string FullName
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public int DaysSober
        {
            get => _soberDays;
            set => SetProperty(ref _soberDays, value);
        }

        public int RelapseCount
        {
            get => _relapseCount;
            set => SetProperty(ref _relapseCount, value);
        }

        public bool IsCoded
        {
            get => _isCoded;
            set => SetProperty(ref _isCoded, value);
        }

        public string Method
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
        }

        public string SoberRank
        {
            get => _rank;
            set => SetProperty(ref _rank, value);
        }
    }
}