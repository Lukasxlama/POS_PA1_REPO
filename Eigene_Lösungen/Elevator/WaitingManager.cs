using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elevator
{
    public static class WaitingManager
    {
        public static Dictionary<FLOOR, Queue<Person>> Queues = new Dictionary<FLOOR, Queue<Person>>()
        {
            { FLOOR.GROUND, new Queue<Person>() },
            { FLOOR.FIRST, new Queue<Person>() },
            { FLOOR.SECOND, new Queue<Person>() }
        };

        public static event Action WaitingListChanged;

        public static void AddPerson(Person p)
        {
            Queues[p.StartFloor].Enqueue(p);
            WaitingListChanged?.Invoke();
        }

        public static bool TryGetPersonAtFloor(FLOOR floor, out Person person)
        {
            if (Queues[floor].Count > 0)
            {
                person = Queues[floor].Dequeue();
                return true;
            }

            person = null;
            return false;
        }

        public static FLOOR GetFloorWithMostWaiting()
        {
            return Queues.OrderByDescending(q => q.Value.Count).First().Key;
        }
    }
}
