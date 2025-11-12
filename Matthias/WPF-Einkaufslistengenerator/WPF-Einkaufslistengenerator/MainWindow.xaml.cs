using System.Collections.ObjectModel;
using System.IO;
using System.Runtime.CompilerServices;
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
using Microsoft.Win32;

namespace WPF_Einkaufslistengenerator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Product> products;
        public ObservableCollection<ShoppinglistProduct> ShoppingList { get; set; } = new ObservableCollection<ShoppinglistProduct>();


        public MainWindow()
        {
            DataContext = this;
            InitializeComponent();
            LoadData();
        }

        public void LoadData()
        {
            products = CsvReader.LoadProducts("C:\\Users\\marot\\Downloads\\Produkte.csv");

            cbGroup.ItemsSource = products.Select(p => p.Group).Distinct().ToList();
            
        }

        private void cbGroup_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbGroup.SelectedItem != null)
            {
                string selectedGroup = cbGroup.SelectedItem.ToString();

                cbProduct.ItemsSource = products
                    .Where(p => p.Group == selectedGroup)
                    .Select(p => p.ProductName)
                    .ToList();
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(tbAmount.Text) &&
                (cbProduct.SelectedItem != null || !string.IsNullOrWhiteSpace(tbCustomProduct.Text)))
            {
                string selectedProduct = !string.IsNullOrWhiteSpace(tbCustomProduct.Text)
                    ? tbCustomProduct.Text
                    : cbProduct.SelectedItem.ToString();


                if (ShoppingList.Any(p => p.ProductName == selectedProduct))
                {
                    ShoppinglistProduct product = ShoppingList.First(p => p.ProductName == selectedProduct);
                    product.ProductAmount += int.Parse(tbAmount.Text);
                }
                else
                    ShoppingList.Add(new ShoppinglistProduct(selectedProduct, int.Parse(tbAmount.Text)));
            }

        }

        public void New_Click(object sender, RoutedEventArgs e)
        {
            ShoppingList.Clear();
        }

        public void Remove_Click(object sender, RoutedEventArgs e)
        {
            lbShopping.SelectedItems.Cast<ShoppinglistProduct>().ToList().ForEach(p => ShoppingList.Remove(p));
        }

        public void Print_Click(object sender, RoutedEventArgs e)
        {
            PrintDialog printDialog = new PrintDialog();
            if (printDialog.ShowDialog() == true)
            { 
                printDialog.PrintVisual(lbShopping, "Listbox Printing.");

            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.DefaultExt = "shoppingList";
            if (saveFileDialog.ShowDialog() == true)
            {
                System.Xml.Serialization.XmlSerializer x = new System.Xml.Serialization.XmlSerializer(ShoppingList.GetType());
                System.IO.FileStream file = System.IO.File.Create(saveFileDialog.FileName);
                x.Serialize(file, ShoppingList);
            }
        }

        private void Load_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == true)
            {
                System.Xml.Serialization.XmlSerializer x = new System.Xml.Serialization.XmlSerializer(ShoppingList.GetType());

                using (Stream reader = new FileStream(openFileDialog.FileName, FileMode.Open))
                {
                    ShoppingList.Clear();
                    
                    foreach (var item in (ObservableCollection<ShoppinglistProduct>)x.Deserialize(reader)) {
                        ShoppingList.Add(item);
                    };
                }
            }
        }
    }
}