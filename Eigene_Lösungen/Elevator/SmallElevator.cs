using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Elevator
{
    public class SmallElevator : Elevator
    {
        private readonly object lockObject = new object();
        private readonly Queue<Person> waitingQueue = new Queue<Person>();
        private FLOOR currentFloor = FLOOR.FIRST;

        public override void Use(Person person)
        {
            lock (this.waitingQueue)
            {
                this.waitingQueue.Enqueue(person);
            }

            while (true)
            {
                lock (this.waitingQueue)
                {
                    if (this.waitingQueue.Peek() == person )
                    {
                        break;
                    }

                    Thread.Sleep(100);
                }
            }

            lock (lockObject)
            {
                this.waitingQueue.Dequeue();

                if (person.StartFloor != this.currentFloor)
                {
                    int floors = Math.Abs((int) person.StartFloor - (int) this.currentFloor);
                    Thread.Sleep(floors * 1000);
                    this.currentFloor = person.StartFloor;
                }

                person.SetStatus(STATUS.IN_ELEVATOR);

                int driveFloors = Math.Abs((int) person.TargetFloor - (int) person.StartFloor);
                Thread.Sleep(driveFloors * 1000);

                this.currentFloor = person.TargetFloor;
            }
        }
    }
}
