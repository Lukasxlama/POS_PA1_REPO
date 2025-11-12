using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfChatSharedResources
{
    public enum MessageType
    {
        ChatMessage,
        LoginMessage,
        RegisterMessage,
        LoggedInDataMessage,
    }

    [Serializable] 
    public class Message
    {
        public MessageType Type { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public string JsonPayload { get; set; }
    }
}
