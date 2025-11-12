using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ChatClient
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 
    public class ChatMessage
    {
        public string name { get; set; }
        public string color { get; set; }
        public string message { get; set; }
    }
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        public ObservableCollection<ChatMessage> ChatMessages { get; set; } = new ObservableCollection<ChatMessage>();
        public ObservableCollection<string> DebugMessages { get; set; } = new ObservableCollection<string>();
        private TcpClient _client;
        private NetworkStream _stream;
        private Thread _receiveThread;
        private string color = $"#{new Random().Next(0x1000000):X6}";

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            ConnectToServer();
            name = char.ConvertFromUtf32(new[] { 0x1F600, 0x1F64F, 0x1F300, 0x1F5FF }[(new Random()).Next(0, 2) * 2] + (new Random()).Next(0, 0x50));
            Title = "Chat Client - " + name;
            txtName.Text = name;
        }

        private string name;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        private void ConnectToServer()
        {
            try
            {
                _client = new TcpClient("127.0.0.1", 12345);
                _stream = _client.GetStream();

                _receiveThread = new Thread(ReceiveMessages);
                _receiveThread.IsBackground = true;
                _receiveThread.Start();

                Dispatcher.Invoke(() => DebugMessages.Add("Zum Server Connected :D"));
            }
            catch (Exception ex)
            {
               Dispatcher.Invoke(() => DebugMessages.Add("Error mit connecten"));
            }
        }

        private void ReceiveMessages()
        {
            byte[] buffer = new byte[1024];
            int bytesRead;

            while (true)
            {
                try
                {
                    bytesRead = _stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    string json = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    try
                    {
                        var chatObj = JsonSerializer.Deserialize<ChatMessage>(json);

                        Dispatcher.Invoke(() => ChatMessages.Add(chatObj));
                    }
                    catch
                    {
                        Dispatcher.Invoke(() => DebugMessages.Add("Invalid JSON format."));
                    }
                }
                catch (Exception ex)
                {
                    Dispatcher.Invoke(() => DebugMessages.Add($"Error: {ex.Message}"));
                    break;
                }
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            _stream?.Close();
            _client?.Close();
            _receiveThread?.Abort();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (_stream == null || !_client.Connected) return;

            string message = txtMessage.Text;
            if (string.IsNullOrWhiteSpace(message)) return;

            string foundName = txtName.Text;
            if (string.IsNullOrWhiteSpace(foundName))
            {
                foundName = name;
            }

            ChatMessage chatObject = new ChatMessage
            {
                name = foundName,
                color = color,
                message = message
            };

            string json = JsonSerializer.Serialize(chatObject);
            byte[] data = Encoding.UTF8.GetBytes(json);
            _stream.Write(data, 0, data.Length);

            chatObject.name = "You";

            Dispatcher.Invoke(() => ChatMessages.Add(chatObject));
            txtMessage.Clear();
        }
    }
}