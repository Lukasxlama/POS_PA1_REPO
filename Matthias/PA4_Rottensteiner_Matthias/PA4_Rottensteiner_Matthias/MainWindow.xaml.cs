using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.RightsManagement;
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
using Microsoft.Win32;

namespace PA4_Rottensteiner_Matthias
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 
    public class MediaTypeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            DataConnection db = new LinqToDB.Data.DataConnection("SQLite", "Data Source=mediadb.db");
            List<mediatype> mediaTypes = new List<mediatype>();
            mediaTypes = db.GetTable<mediatype>().ToList();
            return mediaTypes.FirstOrDefault(mt => mt.id == (int)value)?.name ?? "Unknown Media Type";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return 0;
        }
    }
    public partial class MainWindow : Window
    {
        List<mediatype> mediaTypes = new List<mediatype>();
        public ObservableCollection<media> allMedia { get; set; }  = new ObservableCollection<media>();
        public ObservableCollection<media> shownMedia { get; set; } = new ObservableCollection<media>();
        DataConnection db;
        public MainWindow()
        {
            InitializeComponent();

            DataContext = this;

            loadMedia();
            loadMediaTypes();
        }

        public void loadMedia()
        {
            allMedia.Clear();
            shownMedia.Clear();
            db = new LinqToDB.Data.DataConnection("SQLite", "Data Source=mediadb.db");
            List<media> tempList = db.GetTable<media>().ToList();
            foreach (media m in tempList)
            {
                allMedia.Add(m);
            }

            foreach (media m in allMedia)
            {
                shownMedia.Add(m);
            }
        }

        public void loadMediaTypes()
        {
            db = new LinqToDB.Data.DataConnection("SQLite", "Data Source=mediadb.db");
            mediaTypes = db.GetTable<mediatype>().ToList();
            foreach (mediatype mediaType in mediaTypes) { 
                cbMediaTypes.Items.Add(mediaType.name);
                cbMediaTypeFilter.Items.Add(mediaType.name);
            }
        }

        private void addNewMedia(object sender, RoutedEventArgs e)
        {
            string stringTitle = tbTitle.Text;
            string stringYear = tbYear.Text;
            string stringPublisher = tbPublisher.Text;
            string stringMediaType = cbMediaTypes.SelectedItem as string;

            //checks ob felder daten haben und passen

            if (string.IsNullOrEmpty(stringTitle) || string.IsNullOrEmpty(stringYear) || string.IsNullOrEmpty(stringPublisher) || string.IsNullOrEmpty(stringMediaType))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            try
            {
                int year = int.Parse(stringYear);
            }
            catch (FormatException)
            {
                MessageBox.Show("Year must be a valid number.");
                return;
            }

            mediatype selectedMediaType = mediaTypes.FirstOrDefault(mt => mt.name == stringMediaType);
            if (selectedMediaType == null)
            {
                MessageBox.Show("Selected media type does not exist.");
                return;
            }

            //daten in die db einfügen
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif";
            openFileDialog.ShowDialog();
            if (openFileDialog.FileName == "")
            {
                MessageBox.Show("Please select an image file.");
                return;
            }

            //copy image to Images folder
            string imagepath = copyImageToImages(openFileDialog.FileName);


            //neues element einfügen
            media newMedia = new media
            {
                title = stringTitle,
                year = int.Parse(stringYear),
                mediatype = selectedMediaType.id,
                publisher = stringPublisher,
                image = imagepath
            };

            db.Insert(newMedia);
            //reload ui/media
            loadMedia();
        }

        private void cbMediaTypeFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string selectedMediaTypeString = cbMediaTypeFilter.SelectedItem as string;
            mediatype selectedMediaType = mediaTypes.FirstOrDefault(mt => mt.name == selectedMediaTypeString);
            ObservableCollection<media> tempMedia = new ObservableCollection<media>(allMedia.Where(w => w.mediatype == selectedMediaType.id));
            shownMedia.Clear();
            foreach (media m in tempMedia)
            {
                shownMedia.Add(m);
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchString = tbSearch.Text.Trim().ToLower();
            ObservableCollection<media> tempMedia = new ObservableCollection<media>(allMedia.Where(w => w.title.ToLower().Contains(searchString)));
            shownMedia.Clear();
            foreach (media m in tempMedia)
            {
                shownMedia.Add(m);
            }
        }

        private string copyImageToImages(string path) {
            var imageFolder = System.IO.Path.Combine(Directory.GetCurrentDirectory(), "Images");
            if (!Directory.Exists(imageFolder)) { Directory.CreateDirectory(imageFolder); }
                
            var fileName = System.IO.Path.GetFileName(path);
            var destPath = System.IO.Path.Combine(imageFolder, fileName);
            File.Copy(path, destPath);
            return destPath;
        }

    }
}