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

namespace NQueensGenetic
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int _sliderValue;
        public int SliderValue
        {
            get { return _sliderValue; }
            set
            {
                if (_sliderValue != value)
                {
                    _sliderValue = value;
                    OnPropertyChanged(nameof(SliderValue));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public MainWindow()
        {
            this.DataContext = this;
            InitializeComponent();



        }

        public void ColorSquare(int x, int y)
        {

            Rectangle rect = new Rectangle
            {
                Width = 40,
                Height = 40,
                Fill = Brushes.Red,
                Stroke = Brushes.Black,
                StrokeThickness = 1
            };

            Canvas.SetLeft(rect, x * 40);
            Canvas.SetTop(rect, y * 40);

            field.Children.Add(rect);
        }

        public void SetGridSize(int rows, int cols)
        {
            field.Width = cols * 40;
            field.Height = rows * 40;

            DrawingBrush gridBrush = new DrawingBrush
            {
                TileMode = TileMode.Tile,
                Viewport = new Rect(0, 0, 40, 40),
                ViewportUnits = BrushMappingMode.Absolute,
                Drawing = new GeometryDrawing
                {
                    Geometry = new RectangleGeometry(new Rect(0, 0, 40, 40)),
                    Pen = new Pen(Brushes.Gray, 1)
                }
            };

            field.Background = gridBrush;
            field.Children.Clear();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            SetGridSize(SliderValue, SliderValue);
            
            GeneticAlgo ga = new GeneticAlgo(SliderValue);
            List<int> res = ga.foundGnome.ToList();
            int counter = 0;
            foreach (int item in res)
            {
                ColorSquare(item, counter);
                counter++;
            }

        }
    }
}