using CPR.ViewModel.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CPR.View.Components
{
    public partial class MonthYearPicker : UserControl
    {
        public MonthYearPicker()
        {
            InitializeComponent();

            if (DesignerProperties.GetIsInDesignMode(this))
            {
                MonthSelecter.ItemsSource = new[] { "Jan", "Feb", "Mar" };
                YearSelecter.ItemsSource = new[] { "2000", "2001", "2002" };
                return;
            }

            var lookup = App.ServiceProvider.GetRequiredService<ICprLookupService>();
            MonthSelecter.ItemsSource = lookup.GetMonths();
            YearSelecter.ItemsSource = lookup.GetYears();
        }

        public static readonly DependencyProperty SelectedMonthProperty =
            DependencyProperty.Register(nameof(SelectedMonth),
                                        typeof(string),
                                        typeof(MonthYearPicker), 
                                        new FrameworkPropertyMetadata(null,
                                                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public string SelectedMonth
        {
            get => (string)GetValue(SelectedMonthProperty); set => SetValue(SelectedMonthProperty, value);
        }

        public static readonly DependencyProperty SelectedYearProperty =
            DependencyProperty.Register(nameof(SelectedYear),
                                        typeof(string),
                                        typeof(MonthYearPicker),
                                        new FrameworkPropertyMetadata(null,
                                                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public string SelectedYear
        {
            get => (string)GetValue(SelectedYearProperty); set => SetValue(SelectedYearProperty, value);
        }
    }
}
