using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Drei_Raucher
{
    internal class Agent
    {
        private static readonly Random random = new();

        public static void PlaceRessourcesOnTable()
        {
            var validRessources = new List<Ressources>
            {
                Ressources.Tabak,
                Ressources.Zigarettenpapier,
                Ressources.Streichhölzer
            };

            validRessources = [.. validRessources.OrderBy(r => random.Next())];

            Table.ressource1 = validRessources[0];
            Table.ressource2 = validRessources[1];
        }

        public static void StartLoop(MainWindow main)
        {
            main.
            while (true)
            {
                PlaceRessourcesOnTable();
                Monitor.PulseAll(Table._lock);
                Monitor.Wait(Table._lock);
            }
        }
    }
}
