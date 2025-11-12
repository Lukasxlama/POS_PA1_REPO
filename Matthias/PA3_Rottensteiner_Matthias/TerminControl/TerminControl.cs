using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace TerminControl
{
    public class TerminControl : Control
    {
        static TerminControl()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(TerminControl), new FrameworkPropertyMetadata(typeof(TerminControl)));
        }

        #region Dependency Properties
        public static readonly DependencyProperty dateAndTimeProperty =
            DependencyProperty.Register(nameof(dateAndTime), typeof(DateTime), typeof(TerminControl));

        public DateTime dateAndTime
        {
            get => (DateTime)GetValue(dateAndTimeProperty);
            set => SetValue(dateAndTimeProperty, value);
        }

        public static readonly DependencyProperty titleProperty =
            DependencyProperty.Register(nameof(title), typeof(string), typeof(TerminControl));

        public string title
        {
            get => (string)GetValue(titleProperty);
            set => SetValue(titleProperty, value);
        }

        public static readonly DependencyProperty descriptionProperty =
            DependencyProperty.Register(nameof(description), typeof(string), typeof(TerminControl));

        public string description
        {
            get => (string)GetValue(descriptionProperty);
            set => SetValue(descriptionProperty, value);
        }
        #endregion
    }
}
