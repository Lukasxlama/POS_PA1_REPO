using System.Diagnostics;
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

namespace Drei_Raucher
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OnStartClick(object sender, RoutedEventArgs e)
        {
            Smoker smoker1 = new(Ressources.Tabak);
            Smoker smoker2 = new(Ressources.Zigarettenpapier);
            Smoker smoker3 = new(Ressources.Streichhölzer);

            new Thread(() => Agent.StartLoop(this)).Start(); return;
            new Thread(() => smoker1.StartLoop()).Start();
            new Thread(() => smoker2.StartLoop()).Start();
            new Thread(() => smoker3.StartLoop()).Start();
        }

        private void OnStopClick(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Not implemented");
        }

        internal void SetTableRessources(string ressource1, string ressource2)
        {
            GuiRessource1.Text = ressource1.ToString();
            GuiRessource2.Text = ressource2.ToString();
        }
    }
}