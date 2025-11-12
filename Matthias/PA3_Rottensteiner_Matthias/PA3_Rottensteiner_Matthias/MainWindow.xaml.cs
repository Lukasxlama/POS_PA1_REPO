using System.Collections.ObjectModel;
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
using TerminControl;

namespace PA3_Rottensteiner_Matthias
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<TerminControl.TerminControl> TerminItems { get; set; } = [];
        public TerminControl.TerminControl UndoStorage { get; set; }


        public MainWindow()
        {
            InitializeComponent();

            DataContext = this;

            TerminItems.Add(new TerminControl.TerminControl()
            {
                dateAndTime = DateTime.Now,
                title = "",
                description = ""
            });

            



        }

        private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        { 
            dialog inputDialog = new dialog(new DateTime(), "0", "0");
            if (inputDialog.ShowDialog() == true)
            {
                TerminItems.Add(new TerminControl.TerminControl()
                {
                    dateAndTime = inputDialog.DateTime,
                    title = inputDialog.Title,
                    description = inputDialog.Description
                });
            }
        }

        private void NewCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            //Wieso wollen die Commands nicht? ich habe keinen Plan. Warscheinlich passt das Target oder der DataContext nicht? Intelisense findets allerdings..
            dialog inputDialog = new dialog(new DateTime(), "Neuer Termin", "0");
            if (inputDialog.ShowDialog() == true)
            {
                TerminItems.Add(new TerminControl.TerminControl()
                {
                    dateAndTime = inputDialog.DateTime,
                    title = inputDialog.Title,
                    description = inputDialog.Description
                });
            }
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            TerminItems.RemoveAt(TerminList.SelectedIndex);
        }

        private void MenuItem_Click_2(object sender, RoutedEventArgs e)
        {
            UndoStorage = TerminItems.Last();
            TerminItems.RemoveAt(TerminItems.Count() - 1);
        }

        private void MenuItem_Click_3(object sender, RoutedEventArgs e)
        {
            TerminItems.Add(UndoStorage);
            UndoStorage = null;
        }
    }
}