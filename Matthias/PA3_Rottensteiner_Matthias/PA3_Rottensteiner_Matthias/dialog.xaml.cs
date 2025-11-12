using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Xceed.Wpf.Toolkit;

namespace PA3_Rottensteiner_Matthias
{
    /// <summary>
    /// Interaction logic for dialog.xaml
    /// </summary>
    public partial class dialog : Window
    {
        public dialog(DateTime date, string title, string desc)
        {
            InitializeComponent();
            dateField.Text = date.ToString();
            titleField.Text = title;
            descriptionField.Text = desc;
        }
        private void btnDialogOk_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
        }

        public string Title
        {
            get { return titleField.Text; }
        }

        public string Description
        {
            get { return descriptionField.Text; }
        }

        public DateTime DateTime
        {
            get { return DateTime.Parse(dateField.Text); }
        }

    }
}
