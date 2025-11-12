using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using LinqToDB;
using LinqToDB.Data;

namespace WaldwunderApp
{
    /// <summary>
    /// Interaction logic for DetailDialog.xaml
    /// </summary>
    public class Bilder
{
    public int id { get; set; }
    public int wonder { get; set; }
    public string name { get; set; }
}
public partial class DetailDialog : Window
    {
        public ObservableCollection<BitmapImage> Images { get; set; }



        public Waldwunder Wunder { get; set; }

        public DetailDialog(Waldwunder wunder)
        {
            InitializeComponent();
            this.Wunder = wunder;
            DataContext = this;
            DataConnection db = new LinqToDB.Data.DataConnection("SQLite", "Data Source=Waldwunder.db");

            //there is a table bilder with the columns id, wonder (beeing the id ´of the wonder, aka wunder.id and bild path


            Images = new ObservableCollection<BitmapImage>(
                db.GetTable<Bilder>()
                    .Where(img => img.wonder == wunder.Id)
                    .AsEnumerable()
                    .Select(img =>
                    {
                        //var imagePath = new Uri("pack://application:,,,/images/Ahornriesen1.jpg", UriKind.Absolute);

                        var imagePath = new Uri($"pack://application:,,,/Images/{img.name}", UriKind.Absolute);
                        return new BitmapImage(imagePath);
                    })
            );




        }


    }
}
