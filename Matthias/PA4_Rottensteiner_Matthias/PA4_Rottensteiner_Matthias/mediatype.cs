using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PA4_Rottensteiner_Matthias
{
    [Table("mediatype")]
    public class mediatype
    {
        [Key]
        [Column]
        public int id { get; set; }
        [Column]
        public string name { get; set; }
    }
}
