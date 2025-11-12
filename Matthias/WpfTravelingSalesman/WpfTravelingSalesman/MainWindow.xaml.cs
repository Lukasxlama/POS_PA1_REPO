using System.Text;
using System.Windows;
using System.Windows.Automation.Peers;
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
using Microsoft.EntityFrameworkCore.Storage;

namespace WpfTravelingSalesman
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private int dotSize = 5;

        private List<Place> places = new List<Place>();
        private List<Place> bestPath = new List<Place>();
        private List<Place> worstPath = new List<Place>();
        private Place start;
        private GeneticTravelingSalesman globalGat;
        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            //loadPlacesMicrosoft();
            loadPlacesLinq2DB();

            pahtChoice.Items.Add("Best Path");
            pahtChoice.Items.Add("Worst Path");

        }

        private void putCityOnMap(double lat, double lon, bool isImportant = false)
        {
            Ellipse newCityMarker = new Ellipse();
            newCityMarker.Width = dotSize;
            newCityMarker.Height = dotSize;

            newCityMarker.Fill = Brushes.Red;

            if (isImportant)
            {
                newCityMarker.Fill = Brushes.Blue;
                newCityMarker.Width = dotSize * 4;
                newCityMarker.Height = dotSize * 4;
            }

            (int, int) pixelCoordinates = getPixelCoordinates(lat, lon);

            newCityMarker.SetValue(Canvas.LeftProperty, pixelCoordinates.Item1 - newCityMarker.Width / 2);
            newCityMarker.SetValue(Canvas.TopProperty, pixelCoordinates.Item2 - newCityMarker.Height / 2);

            Map.Children.Add(newCityMarker);
        }

        private (int, int) getPixelCoordinates(double lat, double lon)
        {
            double normalizedLon = (lon - 5.5) / (17.2 - 5.5);
            double normalizedLat = (55.1 - lat) / (55.1 - 45.7);

            double pixelX = normalizedLon * Map.Width;
            double pixelY = normalizedLat * Map.Height;
            return ((int)pixelX, (int)pixelY);
        }

        private void loadPlacesMicrosoft()
        {
            /*
            using (var db = new NaturalEarthContext())
            {
                places = db.Places
                                .Where(p => p.adm0name.Contains("Austria"))
                                .ToList();

                places.AddRange( db.Places
                            .Where(p => p.adm0name.Contains("Germany"))
                            .ToList());
                foreach (var place in places)
                {
                    putCityOnMap(place.latitude, place.longitude);
                }
            }
            */
        }

        private void loadPlacesLinq2DB()
        {
            DataConnection db = new LinqToDB.Data.DataConnection("SQLite", "Data Source=natural-earth.sqlite");
            var table = db.GetTable<Place>();

            places = table
                        .Where(p => p.country.Contains("Austria"))
                        .ToList();
            places.AddRange(table
                        .Where(p => p.country.Contains("Germany"))
                        .ToList());
            foreach (var place in places)
            {
                putCityOnMap(place.latitude, place.longitude);
            }
        }

        private async void drawPathGenetic()
        {
            string searchingText = "Searching";
            foundText.Text = searchingText;
            if (start == null) { start = places[0]; }
            GeneticTravelingSalesman gat = new GeneticTravelingSalesman(places, start);
            globalGat = gat;

            gat.OnBestPathUpdated += (path, fitness) =>
            {
                Dispatcher.Invoke(() =>
                {
                    updatePath(path, fitness);
                    foundText.Text += ".";
                    if (foundText.Text.Length > searchingText.Length + 3)
                    {
                        foundText.Text = foundText.Text.Substring(0, foundText.Text.Length - 3);
                    }
                });
            };

            await Task.Run(() => gat.start());

            bestPath = gat.getBestPath();
            worstPath = gat.getWorstPath();
            updatePath(gat.getBestPath(), gat.getBestFitness());
            foundText.Text = "Finished Search!";
        }

        private void updatePath(List<Place> path, int fitness)
        {
            Map.Children.Clear();

            
            foreach (var place in places)
                putCityOnMap(place.latitude, place.longitude);

            putCityOnMap(path[0].latitude, path[0].longitude, true);

            path.Add(path[0]);
            lengthText.Text = $" {fitness} km";
            pathStart.Text = path[0].name;

            for (int i = 0; i < path.Count - 1; i++)
            {
                Line line = new Line
                {
                    Stroke = Brushes.Black
                };

                (int, int) pixelCoordinatesStart = getPixelCoordinates(path[i].latitude, path[i].longitude);
                line.X1 = pixelCoordinatesStart.Item1;
                line.Y1 = pixelCoordinatesStart.Item2;

                (int, int) pixelCoordinatesEnd = getPixelCoordinates(path[i + 1].latitude, path[i + 1].longitude);
                line.X2 = pixelCoordinatesEnd.Item1;
                line.Y2 = pixelCoordinatesEnd.Item2;

                Map.Children.Add(line);
            }
        }


        private void LabelLength_TextInput(object sender, TextCompositionEventArgs e)
        {
            throw new NotImplementedException();
        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            drawPathGenetic();
        }

        private void Map_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Point mousePosition = e.GetPosition(Map);

            var clickedCoordinates = getLatLonFromPixel(mousePosition.X, mousePosition.Y);

            Place closestCity = GetClosestCity(clickedCoordinates.Item1, clickedCoordinates.Item2);

            // Set this city as the starting city
            start = closestCity;
            pathStart.Text = closestCity.name;

            foreach (var child in Map.Children)
            {
                if (child is Ellipse ellipse && ellipse.Fill == Brushes.Blue)
                {
                    Map.Children.Remove((Ellipse)child);
                    break;
                }
            }
            putCityOnMap(closestCity.latitude, closestCity.longitude, true);
        }

        private (double, double) getLatLonFromPixel(double pixelX, double pixelY)
        {
            double normalizedLon = (pixelX / Map.Width) * (17.2 - 5.5) + 5.5;
            double normalizedLat = (1 - pixelY / Map.Height) * (55.1 - 45.7) + 45.7;

            return (normalizedLat, normalizedLon);
        }

        // Find the closest city based on lat/lon
        private Place GetClosestCity(double lat, double lon)
        {
            Place closestCity = null;
            double minDistance = double.MaxValue;

            foreach (var city in places)
            {
                double distance = GetDistance(city.latitude, city.longitude, lat, lon);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    closestCity = city;
                }
            }

            return closestCity;
        }

        private double GetDistance(double lat1, double lon1, double lat2, double lon2)
        {
            double dLat = (lat2 - lat1) * Math.PI / 180.0;
            double dLon = (lon2 - lon1) * Math.PI / 180.0;

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(lat1 * Math.PI / 180.0) * Math.Cos(lat2 * Math.PI / 180.0) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            double radius = 6371.0; 
            return radius * c; 
        }

        private void pahtChoice_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (pahtChoice.SelectedItem != null)
            {
                string selectedPath = pahtChoice.SelectedItem.ToString();
                if (selectedPath == "Best Path")
                {
                    updatePath(bestPath, GeneticTravelingSalesman.getFitness(bestPath));
                }
                else if (selectedPath == "Worst Path")
                {
                    updatePath(worstPath, GeneticTravelingSalesman.getFitness(worstPath));
                }
            }
        }

        private void Start2Button_Click(object sender, RoutedEventArgs e)
        {
            MinimumSpanningTreeTravelingSalesman mst = new MinimumSpanningTreeTravelingSalesman(places, start);
            bestPath = mst.getBestPath();
            worstPath = mst.getBestPath();
            updatePath(bestPath, GeneticTravelingSalesman.getFitness(bestPath));
        }
    }
    
    }