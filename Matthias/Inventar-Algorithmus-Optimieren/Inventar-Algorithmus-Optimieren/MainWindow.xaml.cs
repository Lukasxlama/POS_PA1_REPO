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

namespace Inventar_Algorithmus_Optimieren
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        public ObservableCollection<Item> Inventory { get; set; }
        public ObservableCollection<Item> AvailableLoot { get; set; }

        private int _remainingSlots;
        public int RemainingSlots
        {
            get => _remainingSlots;
            set
            {
                _remainingSlots = value;
                DataContext = null;
                DataContext = this;
            }
        }

        private int _fullValue;
        public int FullValue
        {
            get => _fullValue;
            set
            {
                _fullValue = value;
                DataContext = null;
                DataContext = this;
            }
        }
        public MainWindow()
        {
            InitializeComponent();

            FullValue = 0;
            int slots = 170;
            RemainingSlots = slots;

            //add 7 test items that are loot from a dragon
            AvailableLoot = new ObservableCollection<Item>
            {
                new Item("1. Dragon Scale", 41, 442),
                new Item("2. Dragon Tooth", 50, 525),
                new Item("3. Dragon Claw", 49, 511),
                new Item("4. Dragon Eye", 59, 593),
                new Item("5. Dragon Heart", 55, 546),
                new Item("6. Dragon Blood", 57, 564),
                new Item("7. Dragon Bone", 60, 617)
            };

            


            Inventory = new ObservableCollection<Item>();

            //use knappsack algorithm to fill inventory
            FillInventoryUsingKnapsack(slots);




            DataContext = this;
        }
        private void FillInventoryUsingKnapsack(int capacity)
        {
            int n = AvailableLoot.Count;
            int[,] dp = new int[n + 1, capacity + 1];
            for (int i = 1; i <= n; i++)
            {
                for (int w = 1; w <= capacity; w++)
                {
                    if (AvailableLoot[i - 1].slot <= w)
                    {
                        dp[i, w] = System.Math.Max(
                            AvailableLoot[i - 1].value + dp[i - 1, w - AvailableLoot[i - 1].slot],
                            dp[i - 1, w]
                        );
                    }
                    else
                    {
                        dp[i, w] = dp[i - 1, w];
                    }
                }
            }

            // Traceback to find selected items
            int remainingCapacity = capacity;
            for (int i = n; i > 0 && remainingCapacity > 0; i--)
            {
                if (dp[i, remainingCapacity] != dp[i - 1, remainingCapacity])
                {
                    Item selectedItem = AvailableLoot[i - 1];
                    Inventory.Add(selectedItem);
                    remainingCapacity -= selectedItem.slot;
                }
            }

            foreach (var item in Inventory)
            {
                FullValue += item.value;
            }
            RemainingSlots = remainingCapacity;
        }
    }
}