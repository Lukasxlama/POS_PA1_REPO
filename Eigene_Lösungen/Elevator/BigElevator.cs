using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Elevator
{
    public class BigElevator : Elevator
    {
        private readonly object lockObject = new object();
        private readonly List<Person> currentPassengers = new List<Person>();
        private bool busy = false;

        private FLOOR? activeStart = FLOOR.FIRST;
        private FLOOR? activeTarget = null;

        public override void Use(Person person)
        {
            lock (this.lockObject)
            {
                while (this.busy && (person.StartFloor != this.activeStart || person.TargetFloor != this.activeTarget))
                {
                    Monitor.Wait(this.lockObject);
                }

                if (!this.busy)
                {
                    this.busy = true;
                    this.activeStart = person.StartFloor;
                    this.activeTarget = person.TargetFloor;
                    this.currentPassengers.Clear();
                }

                this.currentPassengers.Add(person);
                person.SetStatus(STATUS.IN_ELEVATOR);

                Monitor.PulseAll(this.lockObject);
            }

            Thread.Sleep(500);

            int floors = Math.Abs((int) this.activeTarget.Value - (int) this.activeStart.Value);
            Thread.Sleep(floors * 1000);

            lock (this.lockObject)
            {
                this.busy = false;
                this.activeStart = null;
                this.activeTarget = null;
                this.currentPassengers.Clear();

                Monitor.PulseAll(lockObject);
            }
        }
    }
}