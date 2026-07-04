using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace CPR.Model
{
    public abstract class ObservableObject
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(T newValue, ref T currentValue, string propertyName)
        {
            if (Equals(newValue, currentValue)) return false;
            currentValue = newValue;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
