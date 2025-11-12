using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Net.Sockets;
using System.Security.RightsManagement;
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
using NetworkLib;
using WpfChatSharedResources;

namespace WpfChatClient
{
    public partial class MainWindow : Window, NetworkListener<Message>
    {
        public ObservableCollection<ChatMessage> ChatMessages { get; set; } = new ObservableCollection<ChatMessage>();
        public ObservableCollection<ChatRoom> ChatRooms { get; set; } = new ObservableCollection<ChatRoom>();
        public ChatRoom selectedChatRoom { get; set; }
        public Dictionary<string, ObservableCollection<ChatMessage>> messagesPerRoom { get; set; }

        Transfer<Message> t;
        public string name;
        public string color;
        LoginWindow loginwindow;

        public MainWindow()
        {

            DataContext = this;
            InitializeComponent();

            try
            {
                TcpClient client = new TcpClient("localhost", 12345);
                t = new Transfer<Message>(client, this); 
            }
            catch (SocketException ex)
            {
                MessageBox.Show($"Could not connect to server: {ex.Message}", "Connection Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Application.Current.Shutdown();
            }

            //first open LoginWindow and get credentials etc
            //while not recieved sucessfull login, open window, if window closes, check if sucess is set to ture, if not, close 

            login();
        }

        public void OnDebug(string msg, Transfer<Message> t)
        {
            Debug.WriteLine(msg);
        }

        public void OnMessage(Message msg, Transfer<Message> t)
        {
            Dispatcher.Invoke(() =>
            {
                switch (msg.Type)
                {
                    case MessageType.RegisterMessage:
                        RegisterMessage regMsg = JsonSerializer.Deserialize<RegisterMessage>(msg.JsonPayload);
                        if (regMsg != null)
                        {
                            loginwindow.registerMessageRecieved(regMsg);
                        }
                        break;
                    case MessageType.LoginMessage:
                        LoginMessage loginMsg = JsonSerializer.Deserialize<LoginMessage>(msg.JsonPayload);
                        if (loginMsg != null)
                        {
                            loginwindow.loginMessageRecieved(loginMsg);
                        }
                        break;
                    case MessageType.LoggedInDataMessage:
                        LoggedInDataMessage loggedInDataMessage = JsonSerializer.Deserialize<LoggedInDataMessage>(msg.JsonPayload);
                        if (loggedInDataMessage != null)
                        {
                            handleLoggedInDataMessage(loggedInDataMessage, t);
                        }
                        
                        break;
                    case MessageType.ChatMessage:
                        var chatMsg = JsonSerializer.Deserialize<ChatMessage>(msg.JsonPayload);
                        if (chatMsg != null)
                        {
                            ChatMessages.Add(chatMsg);
                        }
                        break;
                    default:
                        Debug.WriteLine($"Received unknown message type: {msg.Type}");
                        break;
                }
            });
        }

        public void OnDisconnect(Transfer<Message> t)
        {
            Debug.WriteLine("Client disconnected");
        }

        private void Send_Button_Click(object sender, RoutedEventArgs e)
        {
            String message = messageBox.Text;

            lstMessages.ScrollIntoView(lstMessages.Items.Count > 0 ? lstMessages.Items[lstMessages.Items.Count - 1] : null);

            if (string.IsNullOrEmpty(message))
            {
                return;
            }


            Guid targetRoomId = selectedChatRoom.RoomId;

            ChatMessage payload = new ChatMessage
            {
                Name = name,
                Color = color,
                Content = message,
                RoomId = targetRoomId
            };

            string json = JsonSerializer.Serialize(payload);

            t.Send(new Message
            {
                Type = MessageType.ChatMessage,
                JsonPayload = json
            });
            messageBox.Clear(); 
        }

        private void Rooms_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            loadMessagesFromLocal();
        }

        private void loadMessagesFromLocal()
        {
            selectedChatRoom = (ChatRoom)Rooms.SelectedItem;
            if (selectedChatRoom != null)
            {
                ChatMessages.Clear();
                if (messagesPerRoom.ContainsKey(selectedChatRoom.RoomId.ToString()))
                {
                    foreach (var msg in messagesPerRoom[selectedChatRoom.RoomId.ToString()])
                    {
                        ChatMessages.Add(msg);
                    }
                }
            }
            lstMessages.ScrollIntoView(lstMessages.Items.Count > 0 ? lstMessages.Items[lstMessages.Items.Count - 1] : null);
        }

        private void handleLoggedInDataMessage(LoggedInDataMessage msg, Transfer<Message> t)
        {
            name = msg.name;
            color = msg.color;
            foreach (ChatRoom room in msg.ChatRooms)
            {
                ChatRooms.Add(new ChatRoom { RoomId = room.RoomId, Name = room.Name, IsPrivate = room.IsPrivate });
            }


            messagesPerRoom = msg.MessagesInRoom.ToDictionary(
                kvp => kvp.Key,
                kvp => new ObservableCollection<ChatMessage>(kvp.Value)
            );

            Rooms.SelectedItem = ChatRooms[0];

            loadMessagesFromLocal();

        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            login();
        }

        private void login()
        {
            ChatMessages.Clear();
            ChatRooms.Clear();
            name = "anon";
            color = "#123123";

            loginwindow = new LoginWindow(t);
            this.Hide();
            loginwindow.ShowDialog();
            bool? result = loginwindow.loggedIn;
            if (result == null) { result = false; }

            if (!(bool)result) { Close(); }
            this.Show();
            name = loginwindow.UserName;
        }
    }
}