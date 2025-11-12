using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfChatSharedResources
{
    [Serializable]
    public class ChatMessage 
    {
        public string Name { get; set; }
        public string Color { get; set; }
        public string Content { get; set; } 
        public Guid RoomId { get; set; }
    }
}
