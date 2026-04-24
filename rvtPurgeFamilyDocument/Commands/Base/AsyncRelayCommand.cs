using System;
using System.Threading.Tasks;
using System.Windows.Input;

namespace rvtPurgeFamilyDocument.Commands.Base
{
    public class AsyncRelayCommand : ICommand
    {
        readonly Func<Task> _execute;
        readonly Func<bool> _canExecute;
        private bool _isExecuting;
        public event EventHandler CanExecuteChanged;
        public event EventHandler<Exception> OnException;

        public AsyncRelayCommand(Func<Task> execute, Func<bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter)
        {
            return _canExecute?.Invoke() ?? true;
        }

        public async void Execute(object parameter)
        {
            if (_isExecuting) return;

            try
            {
                _isExecuting = true;
                await _execute();
            }
            catch (Exception ex)
            {
                OnException?.Invoke(this, ex);
            }
            finally
            {
                _isExecuting = false;
            }
        }
    }
}
