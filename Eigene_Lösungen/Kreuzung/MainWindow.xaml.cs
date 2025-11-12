using System;
using System.Collections.Generic;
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

namespace Kreuzung
{
    public partial class MainWindow : Window
    {
        private Crossroad crossroad;

        public ObservableCollection<Car> NorthCars { get; } = new ObservableCollection<Car>();
        public  ObservableCollection<Car> EastCars { get; } = new ObservableCollection<Car>();
        public ObservableCollection<Car> SouthCars { get; } = new ObservableCollection<Car>();
        public  ObservableCollection<Car> WestCars { get; } = new ObservableCollection<Car>();
        public ObservableCollection<Car> CrossCars { get; } = new ObservableCollection<Car>();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            int carCount = int.Parse(CarCountTextBox.Text);

            string selectedCrossroadType = ((ComboBoxItem)CrossroadTypeComboBox.SelectedItem)?.Content.ToString();
            SetCrossroadType(selectedCrossroadType);

            NorthCars.Clear();
            EastCars.Clear();
            SouthCars.Clear();
            WestCars.Clear();
            CrossCars.Clear();

            for (int i = 0; i < carCount; i++)
            {
                var car = new Car(i, (DIRECTION)new Random(Guid.NewGuid().GetHashCode()).Next(0, 4), this.crossroad);
                car.StatusChanged += Car_StatusChanged;

                UpdateDirectionList(car);
                car.StartDriving();
            }
        }

        private void SetCrossroadType(string type)
        {
            switch (type)
            {
                case "Kleine Kreuzung":
                    this.crossroad = Crossroad.Instance;
                    break;

                case "Große Kreuzung":
                    this.crossroad = LargeCrossroad.Instance;
                    break;

                case "Ampel Kreuzung":
                    break;

                default:
                    this.crossroad = Crossroad.Instance;
                    break;
            }
        }

        private void UpdateDirectionList(Car car)
        {
            switch (car.Direction)
            {
                case DIRECTION.NORTH:
                    NorthCars.Add(car);
                    break;

                case DIRECTION.EAST:
                    EastCars.Add(car);
                    break;

                case DIRECTION.SOUTH:
                    SouthCars.Add(car);
                    break;

                case DIRECTION.WEST:
                    WestCars.Add(car);
                    break;
            }
        }

        private void Car_StatusChanged(object sender, STATUS newStatus)
        {
            var car = (Car)sender;

            Dispatcher.Invoke(() =>
            {
                switch (newStatus)
                {
                    case STATUS.DRIVING:
                        RemoveCarFromLists(car);
                        CrossCars.Add(car);
                        break;

                    case STATUS.FINISHED:
                        RemoveCarFromLists(car);
                        switch (car.Direction)
                        {
                            case DIRECTION.NORTH: NorthCars.Add(car); break;
                            case DIRECTION.EAST: EastCars.Add(car); break;
                            case DIRECTION.SOUTH: SouthCars.Add(car); break;
                            case DIRECTION.WEST: WestCars.Add(car); break;
                        }
                        break;
                }
            });
        }

        private void RemoveCarFromLists(Car car)
        {
            NorthCars.Remove(car);
            EastCars.Remove(car);
            SouthCars.Remove(car);
            WestCars.Remove(car);
            CrossCars.Remove(car);
        }

    }
}