using CPR.ViewModel.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace CPR.ViewModel.Commands
{
    public interface ICprCommand : ICommand
    {
        void UpdateCanExecute();
    }

    public class CprCommand(Action execute, Func<object?, bool>? canExecute=null) : ICprCommand
    {
        public event EventHandler? CanExecuteChanged;        

        public bool CanExecute(object? param)
        {
            return canExecute?.Invoke(param) ?? true;
        }

        public void Execute(object? param)
        {
            if (CanExecute(param)) execute.Invoke();
        }

        public void UpdateCanExecute()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
