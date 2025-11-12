using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Elevator
{
    public class SmallElevator2 : Elevator
    {
        private readonly object lockObject = new object();
        private FLOOR currentFloor = FLOOR.FIRST;
        private bool running = false;

        public SmallElevator2()
        {
            WaitingManager.WaitingListChanged += OnWaitingListChanged;
        }

        private void OnWaitingListChanged()
        {
            lock (this.lockObject)
            {
                Monitor.PulseAll(this.lockObject);
            }
        }

        public override void Use(Person person)
        {
            WaitingManager.AddPerson(person);

            if (!this.running)
            {
                lock (this.lockObject)
                {
                    if (!this.running)
                    {
                        this.running = true;
                        new Thread(RunElevator) { IsBackground = true }.Start();
                    }
                }
            }
        }

        private void RunElevator()
        {
            while (true)
            {
                Person nextPerson = null;

                lock (this.lockObject)
                {
                    if (!WaitingManager.TryGetPersonAtFloor(this.currentFloor, out nextPerson))
                    {
                        if (WaitingManager.Queues.All(queue => queue.Value.Count == 0))
                        {
                            Monitor.Wait(this.lockObject);
                            continue;
                        }

                        FLOOR nextFloor = WaitingManager.GetFloorWithMostWaiting();
                        int diff = Math.Abs((int) nextFloor - (int) this.currentFloor);
                        Thread.Sleep(diff * 1000);
                        this.currentFloor = nextFloor;
                        continue;
                    }
                }

                nextPerson.SetStatus(STATUS.IN_ELEVATOR);
                int floors = Math.Abs((int)nextPerson.TargetFloor - (int)nextPerson.StartFloor);
                Thread.Sleep(floors * 1000);
                this.currentFloor = nextPerson.TargetFloor;
            }
        }
    }
}
