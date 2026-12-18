using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SoberProgress.ViewModel
{
    /// <summary>
    /// Базовый абстрактный класс для всех моделей представления, реализующий механизм уведомления об изменении свойств и запрос закрытия окна.
    /// </summary>
    public abstract class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public event Action<BaseViewModel>? CloseRequested;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        protected void RequestClose()
        {
            CloseRequested?.Invoke(this);
        }
    }
}