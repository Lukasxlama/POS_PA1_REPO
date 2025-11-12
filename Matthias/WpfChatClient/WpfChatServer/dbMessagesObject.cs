using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LinqToDB.Mapping;
using WpfChatSharedResources;

namespace WpfChatServer
{
    [Table(Name = "Messages")]
    public class DbMessage
    {
        [PrimaryKey, Identity]
        [Column(Name = "id")]
        public int Id { get; set; }

        [Column(Name = "userid"), NotNull]
        public int UserId { get; set; }

        [Column(Name = "Content"), NotNull]
        public string Content { get; set; }

        [Column(Name = "timestamp"), NotNull]
        public int Timestamp { get; set; }

        [Column(Name = "RoomId"), NotNull]
        public string RoomId { get; set; }

        [Association(ThisKey = "UserId", OtherKey = "Id", CanBeNull = false)]
        public User User { get; set; }

        [Association(ThisKey = "RoomId", OtherKey = "RoomId", CanBeNull = false)]
        public ChatRoom ChatRoom { get; set; }
    }
}
