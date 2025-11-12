using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Elevator
{
    public class Person
    {
        public int Id { get; set; }
        public FLOOR StartFloor { get; set; }
        public FLOOR TargetFloor { get; set; }
        public STATUS Status { get; set; }

        private readonly Elevator elevator;
        private readonly Thread thread;

        public event PropertyChangedEventHandler PropertyChanged;
        public event EventHandler<STATUS> StatusChanged;

        public string DisplayName => $"Person {Id}";

        public Person(int id, FLOOR startFloor, FLOOR targetFloor, Elevator elevator)
        {
            this.Id = id;
            this.StartFloor = startFloor;
            this.TargetFloor = targetFloor;
            this.Status = STATUS.WAITING;
            this.elevator = elevator;
            this.thread = new Thread(Move) { IsBackground = true };
        }

        public void StartMoving() => this.thread.Start();

        private void Move()
        {
            Random random = new Random();
            Thread.Sleep(random.Next(1000, 10000));

            this.SetStatus(STATUS.MOVING);

            this.elevator.Use(this);

            this.SetStatus(STATUS.ARRIVED);
        }

        public void SetStatus(STATUS newStatus)
        {
            this.Status = newStatus;
            this.StatusChanged?.Invoke(this, newStatus);
        }

    }
}
