using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Elevator
{
    public class Elevator
    {
        public virtual void Use(Person person)
        {
            // Wird in Unterklassen überschrieben
        }
    }
}
