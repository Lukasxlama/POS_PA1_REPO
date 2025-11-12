using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LinqToDB.Mapping;

namespace WpfTravelingSalesman
{
    [Table("Places")]
    public class Place
    {
        [Column]
        public string name { get; set; }
        [Column("adm0name")]
        public string country { get; set; }
        [Column]
        public double latitude { get; set; }
        [Column]
        public double longitude { get; set; }
    }
}
