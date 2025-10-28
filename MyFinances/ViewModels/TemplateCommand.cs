using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MyFinances.ViewModels
{
    public class TemplateCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Func<object, bool> _canExecute;

        public TemplateCommand(Action<object> execute, Func<object, bool> canExecute =  null)
        {
            this._execute = execute?? throw new ArgumentNullException(nameof(_execute));
            this._canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public bool CanExecute(object? parameter) => _canExecute == null || _canExecute(parameter);
        
        public void Execute(object? parameter) => _execute(parameter);
        
    }
}
