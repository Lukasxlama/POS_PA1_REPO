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

namespace StatuenProblem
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

        static bool PlaceQueens(int i, int[] cols, int[] leftDiagonal,
                                  int[] rightDiagonal, List<int> cur)
        {
            int n = cols.Length;

            // base case: If all queens are placed
            // then return true
            if (i == n) return true;

            // Consider the row and try placing
            // queen in all columns one by one
            for (int j = 0; j < n; j++)
            {

                // Check if the queen can be placed
                if (cols[j] == 1 || rightDiagonal[i + j] == 1 ||
                    leftDiagonal[i - j + n - 1] == 1)
                    continue;

                // mark the cell occupied
                cols[j] = 1;
                rightDiagonal[i + j] = 1;
                leftDiagonal[i - j + n - 1] = 1;
                cur.Add(j + 1);

                if (PlaceQueens(i + 1, cols, leftDiagonal,
                                rightDiagonal, cur))
                    return true;

                // remove the queen from current cell
                cur.RemoveAt(cur.Count - 1);
                cols[j] = 0;
                rightDiagonal[i + j] = 0;
                leftDiagonal[i - j + n - 1] = 0;
            }
            return false;
        }

        // Function to find the solution
        // to the N-Queens problem
        static List<int> NQueen(int n)
        {

            // array to mark the occupied cells
            int[] cols = new int[n];
            int[] leftDiagonal = new int[n * 2];
            int[] rightDiagonal = new int[n * 2];
            List<int> cur = new List<int>();

            // If the solution exists
            if (PlaceQueens(0, cols, leftDiagonal,
                                rightDiagonal, cur))
                return cur;

            else return new List<int> { -1 };
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            SetGridSize(SliderValue, SliderValue);
            List<int> res = NQueen(SliderValue);
            int counter = 0;
            foreach (int item in res)
            {
                ColorSquare(item - 1, counter);
                counter++;
            }

        }
    }
}