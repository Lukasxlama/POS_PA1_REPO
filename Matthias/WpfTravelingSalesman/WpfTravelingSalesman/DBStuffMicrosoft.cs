/*

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace WpfTravelingSalesman
{
    public class Place
    {
        [Key]
        public int PK_UID { get; set; }
        public string Name { get; set; }
        public string adm0name { get; set; }
        public string adm0_a3 { get; set; }
        public string adm1name { get; set; }
        public double latitude { get; set; }
        public double longitude { get; set; }

        public int pop_max { get; set; }
        public int pop_min { get; set; }
        [NotMapped]
        public double gtopo30 { get; set; }
        [NotMapped]
        public double timezone { get; set; }
        [NotMapped]
        public Point geom { get; set; }
        [NotMapped]
        public Blob geom_3857 { get; set; }
    }

    public class NaturalEarthContext : DbContext
    {
        public DbSet<Place> Places { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite("Data Source=C:\\Users\\marot\\Downloads\\TSP\\natural-earth.sqlite"); 
        }
    }
}

*/