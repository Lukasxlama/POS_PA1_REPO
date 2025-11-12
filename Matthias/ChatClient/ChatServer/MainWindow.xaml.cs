using System.Collections.ObjectModel;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Windows;
using System.Threading;
using System.Collections.Generic;
using System;
using System.Text.Json;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using System.IO;

namespace ChatServer
{
    public class ChatMessage
    {
        public string name { get; set; }
        public string color { get; set; }
        public string message { get; set; }
        public Guid roomId { get; set; }
        public Guid guid { get; set; } = Guid.NewGuid();
    }

    public partial class MainWindow : Window
    {
        public ObservableCollection<ChatMessage> ChatMessages { get; set; } = new ObservableCollection<ChatMessage>();
        public ObservableCollection<string> DebugMessages { get; set; } = new ObservableCollection<string>();

        private TcpListener _listener;
        private Thread _listenThread;
        private readonly List<TcpClient> _clients = new List<TcpClient>();
        private readonly object _clientLock = new object();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            StartServer();
        }

        private void StartServer()
        {
            _listenThread = new Thread(() =>
            {
                try
                {
                    _listener = new TcpListener(IPAddress.Parse("127.0.0.1"), 12345);
                    _listener.Start();
                    Dispatcher.Invoke(() => DebugMessages.Add("Server started, waiting for clients..."));

                    while (true)
                    {
                        TcpClient client = _listener.AcceptTcpClient();
                        lock (_clientLock) _clients.Add(client);

                        Dispatcher.Invoke(() => DebugMessages.Add("New client connected."));
                        ThreadPool.QueueUserWorkItem(HandleClient, client);
                    }
                }
                catch (Exception ex)
                {
                    Dispatcher.Invoke(() => DebugMessages.Add("Server error: " + ex.Message));
                }
            });

            _listenThread.IsBackground = true;
            _listenThread.Start();
        }

        private void HandleClient(object obj)
        {
            TcpClient client = (TcpClient)obj;
            NetworkStream stream = client.GetStream();
            byte[] buffer = new byte[1024];

            try
            {
                while (true)
                {
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    string json = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    try
                    {
                        var chatObj = JsonSerializer.Deserialize<ChatMessage>(json);

                        Dispatcher.Invoke(() => ChatMessages.Add(chatObj));
                        BroadcastMessage(chatObj, client);
                    }
                    catch
                    {
                        Dispatcher.Invoke(() => DebugMessages.Add("Invalid JSON format."));
                    }
                }
            }
            catch (Exception ex)
            {
                Dispatcher.Invoke(() => DebugMessages.Add("Client error: " + ex.Message));
            }
            finally
            {
                lock (_clientLock) _clients.Remove(client);
                stream.Close();
                client.Close();
            }
        }

        private void BroadcastMessage(ChatMessage message, TcpClient excludeClient = null)
        {

            string json = JsonSerializer.Serialize(message);
            byte[] data = Encoding.UTF8.GetBytes(json);

            lock (_clientLock)
            {
                foreach (var client in _clients)
                {
                    if (client != excludeClient && client.Connected)
                    {
                        try
                        {
                            NetworkStream stream = client.GetStream();
                            stream.Write(data, 0, data.Length);
                        }
                        catch
                        {
                            Dispatcher.Invoke(() => DebugMessages.Add("Broadcast error: "));
                        }
                    }
                }
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string message = txtMessage.Text;
            if (string.IsNullOrWhiteSpace(message)) return;

            var chatMessage = new ChatMessage
            {
                name = "Server",
                color = "#FFFFFF",
                message = message
            };
            Dispatcher.Invoke(() => ChatMessages.Add(chatMessage));
            BroadcastMessage(chatMessage);

            txtMessage.Clear();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);

            _listener?.Stop();

            lock (_clientLock)
            {
                foreach (var client in _clients)
                {
                    try
                    {
                        client.Close();
                    }
                    catch { }
                }
            }

            _listenThread?.Abort();
        }
    }
}
