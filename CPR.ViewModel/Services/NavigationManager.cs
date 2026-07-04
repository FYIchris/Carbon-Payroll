using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.ViewModel.Services
{
    public class NavigationManager(DefaultVm dflt)
    {
        //A class to abstract away navigation roles from the main viewmodel
        public event Action? NavigationChanged;

        private bool _canNavigateForward;
        public bool CanNavigateForward 
        {
            get => _canNavigateForward;
            private set
            {
                if (value == _canNavigateForward) return;
                _canNavigateForward = value;
                CurrentVm.CanNavigateForward = value;
            }
        }

        private bool _canNavigateBack;
        public bool CanNavigateBack 
        {
            get => _canNavigateBack;
            private set
            {
                if (value == _canNavigateBack) return;
                _canNavigateBack = value;
                CurrentVm.CanNavigateBack = value;
            }
        }

        private ICprViewModel _currentVm = dflt;
        public ICprViewModel CurrentVm
        {
            get => _currentVm;
            private set
            {
                if (_currentVm == value) return;
                _currentVm = value;
                NavigationChanged?.Invoke();
            }
        }

        //Navigation history contained a pair of stacks
        private Stack<ICprViewModel> _forwardStack = [];
        private Stack<ICprViewModel> _backStack = [];

        public void NavigateTo(ICprViewModel newVm, bool omitHistory=false)
        {
            if (!omitHistory) 
            {
                if (CurrentVm == newVm) return;
                var storeVm = CurrentVm;
                _backStack.Push(storeVm);
                _forwardStack.Clear();
                UpdateCanNavigateForwardBack();
            }            
            CurrentVm = newVm;
        }

        public void ClearHistory()
        {
            _forwardStack.Clear();
            _backStack.Clear();
            UpdateCanNavigateForwardBack();
        }

        public void Forward()
        {
            ForwardOrBack(true);
        }

        public void Back()
        {
            ForwardOrBack(false);
        }

        private void ForwardOrBack(bool forward)
        {
            Stack<ICprViewModel> stackA;
            Stack<ICprViewModel> stackB;

            if (forward)
            {
                stackA = _forwardStack;
                stackB = _backStack;
            }
            else
            {
                stackA = _backStack;
                stackB = _forwardStack;
            }

            if (stackA.Count == 0) 
            {
                return;
            }
            var storeCurrent = CurrentVm;
            CurrentVm = stackA.Pop();

            if (CurrentVm != storeCurrent)
            {
                stackB.Push(storeCurrent);
            }
            else stackA.Push(storeCurrent);

            if (forward)
            {
                _forwardStack = stackA;
                _backStack = stackB;
            }
            else
            {
                _forwardStack = stackB;
                _backStack = stackA;
            }

            UpdateCanNavigateForwardBack();
        }

        private void UpdateCanNavigateForwardBack()
        {
            CanNavigateForward = _forwardStack.Count > 0;
            CanNavigateBack = _backStack.Count > 0;
        }
    }
}
