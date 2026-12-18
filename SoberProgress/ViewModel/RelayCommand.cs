using System;
using System.Windows.Input;

namespace SoberProgress.ViewModel.Commands
{
    /// <summary>
    /// Универсальная реализация интерфейса <see cref="ICommand"/> для привязки действий и условий их выполнения к элементам интерфейса.
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="RelayCommand"/>.
        /// </summary>
        /// <param name="execute">Делегат, выполняемый при вызове команды.</param>
        /// <param name="canExecute">Необязательный делегат, определяющий возможность выполнения команды.</param>
        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged;

        /// <summary>
        /// Вызывает событие <see cref="CanExecuteChanged"/>, уведомляя интерфейс о необходимости повторно проверить доступность команды.
        /// </summary>
        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }

        bool ICommand.CanExecute(object? parameter) => _canExecute == null || _canExecute();

        void ICommand.Execute(object? parameter) => _execute();
    }
}