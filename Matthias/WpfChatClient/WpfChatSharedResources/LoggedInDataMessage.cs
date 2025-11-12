using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfChatSharedResources
{
    [Serializable]
    public class LoggedInDataMessage
    {
        public string name { get; set; }
        public string display_name { get; set; }
        public string color { get; set; }

        public Guid EveryoneRoomId { get; set; }

        public List<ChatRoom> ChatRooms { get; set; }
        public Dictionary<string, List<ChatMessage>> MessagesInRoom { get; set; }

    }
}
