using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;

namespace Drei_Raucher
{
    internal class Smoker(Ressources hasUnlimitedRessourceOf)
    {
        public Ressources hasUnlimitedRessourceOf = hasUnlimitedRessourceOf;
        public Ressources ressource1 = Ressources.None;
        public Ressources ressource2 = Ressources.None;

        private bool CanSmoke()
        {
            return Table.ressource1 != Ressources.None &&
                   Table.ressource2 != Ressources.None &&
                   Table.ressource1 != hasUnlimitedRessourceOf &&
                   Table.ressource2 != hasUnlimitedRessourceOf;
        }

        public void StartLoop()
        {
            while (true)
            {
                lock (Table._lock)
                {
                    while (!CanSmoke())
                    {
                        Monitor.Wait(Table._lock);
                    }

                    Table.ressource1 = Ressources.None;
                    Table.ressource2 = Ressources.None;

                    Monitor.PulseAll(Table._lock);
                }

                Thread.Sleep(1000);
            }
        }
    }
}
