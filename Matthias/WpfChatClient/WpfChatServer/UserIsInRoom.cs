using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LinqToDB.Mapping;
using WpfChatSharedResources;

namespace WpfChatServer
{
    [Table(Name = "UserIsInRoom")]
    public class UserIsInRoom
    {
        [Column(Name = "userid"), NotNull]
        public int UserId { get; set; }

        [Column(Name = "roomid"), NotNull]
        public string RoomId { get; set; }

        [Column(Name = "isAdmin"), NotNull]
        public bool IsAdmin { get; set; } = false;

        [Association(ThisKey = "UserId", OtherKey = "Id", CanBeNull = false)]
        public User User { get; set; }

        [Association(ThisKey = "RoomId", OtherKey = "RoomId", CanBeNull = false)]
        public ChatRoom ChatRoom { get; set; }

    }

}
