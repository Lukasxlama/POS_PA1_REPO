using System.Collections.ObjectModel;
using System.Numerics;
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
using LinqToDB;
    using LinqToDB.Data;


namespace WaldwunderApp
{
    public partial class MainWindow : Window
    {
        private int dotSize = 15;
        public ObservableCollection<Waldwunder> foundWonders { get; set; } = new ObservableCollection<Waldwunder>();
        public List<Waldwunder> allWonders { get; set; } = new List<Waldwunder>();
        public MainWindow()
        {

            InitializeComponent();
            loadWonders();
            DataContext = this;
        }

        private void loadWonders()
        {
            DataConnection db = new LinqToDB.Data.DataConnection("SQLite", "Data Source=Waldwunder.db");
            var table = db.GetTable<Waldwunder>();

            allWonders = table.ToList();
            foundWonders = new ObservableCollection<Waldwunder>(allWonders);

            foreach (Waldwunder wunder in foundWonders)
            {
                putMarkerOnMap(wunder.Latitude, wunder.Longitude, Brushes.Lime);
            }
        }

        private void putMarkerOnMap(double lat, double lon, Brush color)
        {
            Ellipse newWonderMarker = new Ellipse();
            newWonderMarker.Width = dotSize;
            newWonderMarker.Height = dotSize;

            newWonderMarker.Fill = color;

            (int, int) pixelCoordinates = getPixelCoordinates(lat, lon);

            newWonderMarker.SetValue(Canvas.LeftProperty, pixelCoordinates.Item1 - newWonderMarker.Width / 2);
            newWonderMarker.SetValue(Canvas.TopProperty, pixelCoordinates.Item2 - newWonderMarker.Height / 2);

            Map.Children.Add(newWonderMarker);
        }

        private (int, int) getPixelCoordinates(double lat, double lon)
        {
            double minLat = 46.308597;
            double maxLat = 49.063175;
            double minLon = 9.362383;
            double maxLon = 17.231941;

            double normalizedLon = (lon - minLon) / (maxLon - minLon);
            double normalizedLat = (maxLat - lat) / (maxLat - minLat); 

            double pixelX = normalizedLon * Map.Width;
            double pixelY = normalizedLat * Map.Height;

            return ((int)pixelX, (int)pixelY);
        }

        private void lstWonders_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Map.Children.Clear();
            foreach (Waldwunder wunder in foundWonders)
            {
                putMarkerOnMap(wunder.Latitude, wunder.Longitude, Brushes.Lime);
            }

            var selectedWunder = (Waldwunder)lstWonders.SelectedItem;
            putMarkerOnMap(selectedWunder.Latitude, selectedWunder.Longitude, Brushes.Red);
        }

        private void Map_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Map.Children.Clear();
            Point click = e.GetPosition(Map);

            Waldwunder closestWonder = null;
            double minDistance = double.MaxValue;

            foreach (Waldwunder wunder in foundWonders)
            {
                putMarkerOnMap(wunder.Latitude, wunder.Longitude, Brushes.Lime);
                (int x, int y) = getPixelCoordinates(wunder.Latitude, wunder.Longitude);

                double dx = click.X - x;
                double dy = click.Y - y;
                double distance = Math.Sqrt(dx * dx + dy * dy);

                if (distance < minDistance)
                {
                    minDistance = distance;
                    closestWonder = wunder;
                }
            }

            if (closestWonder != null)
            {
                putMarkerOnMap(closestWonder.Latitude, closestWonder.Longitude, Brushes.Red);
                lstWonders.SelectedItem = closestWonder;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string name = NameField.Text;
            string type = TypeField.Text;

            string LatFieldString = LatField.Text;
            string LonFieldString = LonField.Text;
            (double?, double?) cords = (null, null);
            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(type) && string.IsNullOrEmpty(LatFieldString) && string.IsNullOrEmpty(LonFieldString))
            {
                foundWonders.Clear();
                foreach (Waldwunder w in allWonders)
                {
                    foundWonders.Add(w);
                }
                return;
            }

            if (!string.IsNullOrEmpty(LatFieldString) && !string.IsNullOrEmpty(LonFieldString))
            {
                try
                {
                    cords = (double.Parse(LatFieldString), double.Parse(LonFieldString));
                }
                catch (FormatException)
                {
                    MessageBox.Show("Please enter valid coordinates.");
                    return;
                }
            }

            foundWonders.Clear();
            

            ObservableCollection<Waldwunder> tempWonders = new ObservableCollection<Waldwunder>(
            allWonders.Where(w =>
                (!string.IsNullOrEmpty(name) && w.Name.Contains(name, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrEmpty(type) && w.Type.Contains(type, StringComparison.OrdinalIgnoreCase)) ||
                (cords.Item1.HasValue && cords.Item2.HasValue &&
                 Math.Abs(w.Latitude - cords.Item1.Value) < 0.05 &&
                 Math.Abs(w.Longitude - cords.Item2.Value) < 0.05)
            ));

            foreach (Waldwunder w in tempWonders)
            {
                foundWonders.Add(w);
            }


        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            //open the details dialog window with the selected wonder
            //
            Waldwunder selectedWunder = (Waldwunder)lstWonders.SelectedItem;
            if (selectedWunder == null) { MessageBox.Show("Please select a wonder to view its details."); return; }

            DetailDialog detailDialog = new DetailDialog(selectedWunder);
            detailDialog.Owner = this;
            detailDialog.Show();

        }

        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            NewWonder newWonder = new NewWonder();
            newWonder.Owner = this;
            newWonder.Show();
        }
    }
}