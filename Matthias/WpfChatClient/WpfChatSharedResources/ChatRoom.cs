using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LinqToDB.Mapping;

namespace WpfChatSharedResources
{
    [Table(Name = "ChatRooms")]
    public class ChatRoom
    {
        [PrimaryKey]
        [Column(Name = "roomId")]
        public Guid RoomId { get; set; }

        [Column(Name = "name"), NotNull]
        public string Name { get; set; }

        [Column(Name = "isPrivate"), NotNull]
        public bool IsPrivate { get; set; } = false;
    }
}
