using System.Collections.ObjectModel;
using System.Net.Sockets;
using System.Net;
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
using NetworkLib;
using System.Diagnostics;
using System.ComponentModel.DataAnnotations;
using WpfChatSharedResources;
using System.Text.Json;
using LinqToDB.Data;
using LinqToDB;
using static LinqToDB.Reflection.Methods.LinqToDB.Insert;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WpfChatServer
{


    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, NetworkListener<Message>
    {

        DataConnection db;
        public ObservableCollection<string> DebugMessages { get; set; } = new ObservableCollection<string>();
        private Thread _listenThread;
        private readonly object _clientLock = new object();
        List<Transfer<Message>> transfers = new List<Transfer<Message>>();
        Dictionary<Transfer<Message>, User> users = new Dictionary<Transfer<Message>, User>();
        public Guid everyone = Guid.Parse("8fe7f72b-5337-452b-a895-7bf64824fbeb");
        public MainWindow()
        {
            db = new LinqToDB.Data.DataConnection("SQLite", "Data Source=server.db");
            this.DataContext = this;
            InitializeComponent();
            StartServer();
        }

        private void StartServer()
        {
            _listenThread = new Thread(() =>
            {
                try
                {
                    TcpListener serverSock = new TcpListener(IPAddress.Any, 12345);
                    serverSock.Start();
                    Debug.WriteLine("Server started on port 12345");
                    while (true)
                    {
                        TcpClient client = null;
                        try
                        {
                            client = serverSock.AcceptTcpClient();
                            lock (_clientLock)
                            {
                                Transfer<Message> transfer = new Transfer<Message>(client, this);
                                Dispatcher.Invoke(() => DebugMessages.Add("New client connected."));
                                Debug.WriteLine("Client connected");
                                transfers.Add(transfer);
                                users.Add(transfer, new User());
                            }
                        }
                        catch
                        {
                            Dispatcher.Invoke(() => DebugMessages.Add("Internal Server Error."));
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Error: " + ex.Message);
                    Dispatcher.Invoke(() => DebugMessages.Add("Internal Server Error."));
                }
            });

            _listenThread.IsBackground = true;
            _listenThread.Start();
        }

        public void OnDebug(string msg, Transfer<Message> t)
        {
            Debug.WriteLine(msg);
        }

        public void OnMessage(Message msg, Transfer<Message> t)
        {
            switch (msg.Type)
            {
                case MessageType.RegisterMessage:
                    handleRegisterMessage(msg, t);
                    break;
                case MessageType.LoginMessage:
                    handleLoginMessage(msg, t);
                    break;
                case MessageType.ChatMessage:
                    User s = users[t];
                    foreach (Transfer<Message> tr in transfers)
                    {
                        tr.Send(msg);
                    }

                    addMessageToDatabase(msg, t);
                    break;
                default:
                    Debug.WriteLine($"Received unknown message type: {msg.Type}");
                    break;
            }

        }

        public void addMessageToDatabase(Message msg, Transfer<Message> t)
        {
            ChatMessage chatMessage = JsonSerializer.Deserialize<ChatMessage>(msg.JsonPayload);

            db.Insert(new DbMessage
            {
                UserId = users[t].Id,
                Content = chatMessage.Content,
                //convert to unix timestamp
                Timestamp = (int)((DateTimeOffset)msg.Timestamp).ToUnixTimeSeconds(),
                RoomId = chatMessage.RoomId.ToString(),
            });
        }

        public void OnDisconnect(Transfer<Message> t)
        {
            Debug.WriteLine("Client disconnected");
        }

        private User? validateUser(string username, string password)
        {
            // checks if user in database, if not , returns false
            var Table = db.GetTable<User>();
            var user = Table.FirstOrDefault(u => u.Name == username && u.Password == password);
            if (user != null)
            {
                return user;
            }
            return null;
        }

        private void handleRegisterMessage(Message msg, Transfer<Message> t)
        {
            RegisterMessage payload = JsonSerializer.Deserialize<RegisterMessage>(msg.JsonPayload);

            //validate Registration here

            //check if username is already taken
            // no need to set to false, as already set to false by default

            var Table = db.GetTable<User>();
            var existingUser = Table.FirstOrDefault(u => u.Name == payload.name);
            if (existingUser == null) { payload.success = true; }
            else { payload.errorMessage = "Username already taken.";}

            // insert into db

            db.Insert(new User
            {
                Name = payload.name,
                Password = payload.password,
                Color = "#CCE6F8"
            });

            db.Insert(new UserIsInRoom
            {
                UserId = db.GetTable<User>().First(u => u.Name == payload.name).Id,
                RoomId = everyone.ToString()
            });


            if (payload.success)
            {
                Dispatcher.Invoke(() => DebugMessages.Add("Client registered successfully"));
            }
            else
            {
                Dispatcher.Invoke(() => DebugMessages.Add("Client tried to register unsuccessfully."));
            }

            Message returnMessage = new Message
            {
                Type = MessageType.RegisterMessage,
                JsonPayload = JsonSerializer.Serialize(payload)
            };
            t.Send(returnMessage);
        }

        private void handleLoginMessage(Message msg, Transfer<Message> t) {
            LoginMessage payload = JsonSerializer.Deserialize<LoginMessage>(msg.JsonPayload);

            User user = validateUser(payload.name, payload.password);
            if (user != null)
            {
                payload.success = true;
                users[t] = user;
            }

            if (payload.success)
            {
                Dispatcher.Invoke(() => DebugMessages.Add("Client logged in successfully."));
            }
            else
            {
                Dispatcher.Invoke(() => DebugMessages.Add("Client tried to log in unsuccessfully."));
            }

            Message returnMessage = new Message
            {
                Type = MessageType.LoginMessage,
                JsonPayload = JsonSerializer.Serialize(payload)
            };
            t.Send(returnMessage);

            //now send the necicarry data like name, (later) message histories maybe etc. for now just name, display name, color
            List<ChatRoom> chatRooms = getChatRoomsOfUser(user.Id);

            LoggedInDataMessage dataPayload = new LoggedInDataMessage
            {
                name = payload.name,
                display_name = users[t].DisplayName, 
                color = users[t].Color,
                EveryoneRoomId = everyone,
                ChatRooms = chatRooms,
                MessagesInRoom = getMessageInRoom(chatRooms)
            };

            Message dataMessage = new Message
            {
                Type = MessageType.LoggedInDataMessage,
                JsonPayload = JsonSerializer.Serialize(dataPayload)
            };

            t.Send(dataMessage);
        }

        private List<ChatRoom> getChatRoomsOfUser(int id)
        {
            //db get table UserIsInRoom containg userids and roomids and return a list of all rooms the user is in

            var roomIds = db.GetTable<UserIsInRoom>()
                            .Where(uir => uir.UserId == id)
                            .Select(uir => uir.RoomId)
                            .ToList();

            List<ChatRoom> chatRooms = db.GetTable<ChatRoom>()
                              .Where(room => roomIds.Contains(room.RoomId.ToString()))
                              .Select(room => new ChatRoom
                              {
                                  RoomId = room.RoomId,
                                  Name = room.Name,
                                  IsPrivate = room.IsPrivate
                              })
                              .ToList();

            return chatRooms;
        }

        private Dictionary<string, List<ChatMessage>> getMessageInRoom(List<ChatRoom> rooms)
        {
            Dictionary<string, List<ChatMessage>> MessagesInRoom = new Dictionary<string, List<ChatMessage>>();
            foreach (var room in rooms)
            {
                
                var messages = (from m in db.GetTable<DbMessage>()
                                join u in db.GetTable<User>() on m.UserId equals u.Id
                                where m.RoomId == room.RoomId.ToString()
                                orderby m.Timestamp 
                                select new ChatMessage
                                {
                                    Content = m.Content,
                                    Name = u.DisplayName,
                                    Color = u.Color,
                                    RoomId = Guid.Parse(m.RoomId)
                                }).ToList();
                MessagesInRoom[room.RoomId.ToString()] = new List<ChatMessage>(messages);
            }
            return MessagesInRoom;
        }
    }
}