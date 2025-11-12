using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Drei_Raucher
{
    internal class Table
    {
        public static Ressources ressource1 = Ressources.None;
        public static Ressources ressource2 = Ressources.None;
        public static object _lock = new();
    }
}
