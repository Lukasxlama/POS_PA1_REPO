using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventar_Algorithmus_Optimieren
{
    public class Item
    {
        public string name { get; set; }
        public int slot { get; set; }
        public int value { get; set; }

        public Item(string name, int slot, int value)
        {
            this.name = name;
            this.slot = slot;
            this.value = value;
        }
    }
}
