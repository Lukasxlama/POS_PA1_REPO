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

namespace Videoplayer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<MediaItem> Playlist { get; set; }
        public ObservableCollection<MediaItem> History { get; set; }

        public MainWindow()
        {
            History = new ObservableCollection<MediaItem>();
            var mediaUris = new List<Uri>
            {
                new Uri(@"C:\Users\marot\Downloads\Cat on Trampoline.mp4"),
                new Uri(@"C:\Users\marot\Downloads\Fat Cat.mp4"),
                new Uri(@"C:\Users\marot\Downloads\Cat on Trampoline.mp4")
            };

            Playlist = new ObservableCollection<MediaItem>(mediaUris.Select(uri => new MediaItem(uri)));

            InitializeComponent();

            playlist.ItemsSource = Playlist;
            history.ItemsSource = History;
            if (Playlist.Count > 0)
            {
                video.Source = new Uri(Playlist[0].FullPath);
                video.Play();
            }
        }

        private void hideHistory_Click(object sender, RoutedEventArgs e)
        {
            history.Visibility = Visibility.Collapsed; 

        }

        private void hidePlaylist_Click(object sender, RoutedEventArgs e)
        {
        }

        private void add_Click(object sender, RoutedEventArgs e)
        {
            //show file picker, can pick files and directorys. Depending on what is picked there is different behaviour, with a file it gets added to playlist, with a directory that directory and its sub directorys are searched for files

            

        }

        private void video_MediaEnded(object sender, RoutedEventArgs e)
        {

        }

        private void playlist_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (playlist.SelectedItem is MediaItem selectedMedia)
            {
                MessageBox.Show($"Selected: {selectedMedia.FullPath}");
            }
        }

        private void play_Click(object sender, RoutedEventArgs e)
        {
            video.Play();
        }

        private void pause_Click(object sender, RoutedEventArgs e)
        {
            video.Pause();

        }

        private void stop_Click(object sender, RoutedEventArgs e)
        {
            video.Stop();
        }

        private void next_Click(object sender, RoutedEventArgs e)
        {
            if (Playlist.Count > 1)
            {
                History.Add(Playlist[0]);  
                Playlist.RemoveAt(0); 
                video.Source = new Uri(Playlist[0].FullPath);
            }
        }

        private void previous_Click(object sender, RoutedEventArgs e)
        {
            if (History.Count > 0)
            {
                video.Source = new Uri(History[History.Count - 1].FullPath);
                
            }
        }

        private void mute_Click(object sender, RoutedEventArgs e)
        {
            

        }

        private void history_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (history.SelectedItem is MediaItem selectedMedia)
            {
                MessageBox.Show($"Selected: {selectedMedia.FullPath}");
            }

        }
    }
    public class MediaItem
    {
        public string FileName { get; }
        public string FullPath { get; }

        public MediaItem(Uri uri)
        {
            FullPath = uri.LocalPath;
            FileName = System.IO.Path.GetFileName(FullPath);
        }
    }
}