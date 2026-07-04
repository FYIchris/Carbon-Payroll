using CPR.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace CPR.ViewModel.Components
{
    public class MonthYearPickerVm
    {
        public ObservableCollection<string> Months { get; } = new(Cpr.GetMonthsAsString());
        public ObservableCollection<string> Years { get; } = new(Cpr.GetYears());
    }
}
