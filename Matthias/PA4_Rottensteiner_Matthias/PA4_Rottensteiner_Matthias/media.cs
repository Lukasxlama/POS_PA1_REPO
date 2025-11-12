using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PA4_Rottensteiner_Matthias
{
    [Table("media")]
    public class media
    {
        [Key]
        [Column]
        int id { get; set; }
        [Column]
        public string title { get; set; }
        [Column]
        public int year { get; set; }
        [Column]
        public int mediatype { get; set; }
        [Column]
        public string publisher { get; set; }
        [Column]
        public string image { get; set; }
    }
}
