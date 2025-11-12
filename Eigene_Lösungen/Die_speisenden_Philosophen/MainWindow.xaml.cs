using System.Windows;

namespace Die_speisenden_Philosophen
{
    public partial class MainWindow : Window
    {
        private Philosopher? p1;
        private Philosopher? p2;
        private Philosopher? p3;
        private Philosopher? p4;
        private Philosopher? p5;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void SwitchStartStopButtons()
        {
            StartButton.IsEnabled = !StartButton.IsEnabled;
            StopButton.IsEnabled = !StopButton.IsEnabled;
        }

        private void StartGame(object sender, RoutedEventArgs e)
        {
            Fork fork1 = new(1);
            Fork fork2 = new(2);
            Fork fork3 = new(3);
            Fork fork4 = new(4);
            Fork fork5 = new(5);

            p1 = new Philosopher(fork5, fork1, status1);
            p2 = new Philosopher(fork1, fork2, status2);
            p3 = new Philosopher(fork2, fork3, status3);
            p4 = new Philosopher(fork3, fork4, status4);
            p5 = new Philosopher(fork4, fork5, status5);

            if (!int.TryParse(MeanThink.Text, out int meanThink))
            {
                MessageBox.Show("Bitte eine gültige Zahl bei 'Durchschnittszeit' eingeben.");
                return;
            }

            if (!int.TryParse(MeanEat.Text, out int meanEat))
            {
                MessageBox.Show("Bitte eine gültige Zahl bei 'Essensdurchschnitt' eingeben.");
                return;
            }

            if (!int.TryParse(VarianceThink.Text, out int varianceThink))
            {
                MessageBox.Show("Bitte eine gültige Zahl bei 'Denk-Varianz' eingeben.");
                return;
            }

            if (!int.TryParse(VarianceEat.Text, out int varianceEat))
            {
                MessageBox.Show("Bitte eine gültige Zahl bei 'Essens-Varianz' eingeben.");
                return;
            }

            if (!int.TryParse(TakeForkTime.Text, out int takeForkTime))
            {
                MessageBox.Show("Bitte eine gültige Zahl bei 'Aufhebzeit (Gabel)' eingeben.");
                return;
            }

            Philosopher.MeanThink = meanThink;
            Philosopher.MeanEat = meanEat;
            Philosopher.VarianceThink = varianceThink;
            Philosopher.VarianceEat = varianceEat;
            Philosopher.TakeFork = takeForkTime;

            p1.StartThread();
            p2.StartThread();
            p3.StartThread();
            p4.StartThread();
            p5.StartThread();

            SwitchStartStopButtons();
        }

        private void EndGame(object sender, RoutedEventArgs e)
        {
            p1?.StopThread();
            p2?.StopThread();
            p3?.StopThread();
            p4?.StopThread();
            p5?.StopThread();

            SwitchStartStopButtons();
        }
    }
}