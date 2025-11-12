using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LinqToDB.Mapping;


namespace WpfChatSharedResources
{

    [Table(Name = "Users")]
    public class User
    {
        [PrimaryKey, Identity]
        [Column(Name = "id")]
        public int Id { get; set; }

        [Column(Name = "password"), NotNull]
        public string Password { get; set; }

        [Column(Name = "display_name")]
        public string DisplayName { get; set; }

        [Column(Name = "name"), NotNull]
        public string Name { get; set; }

        [Column(Name = "color"), NotNull]
        public string Color { get; set; }
    }

}
