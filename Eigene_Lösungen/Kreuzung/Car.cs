using System;
using System.ComponentModel;
using System.Threading;

namespace Kreuzung
{
    public class Car : INotifyPropertyChanged
    {
        public int Id { get; }
        public DIRECTION Direction { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
        public event EventHandler<STATUS> StatusChanged;

        private STATUS status;
        public STATUS Status
        {
            get => status;
            set
            {
                if (status != value)
                {
                    status = value;
                    OnPropertyChanged(nameof(Status));
                    StatusChanged?.Invoke(this, status);
                }
            }
        }

        public string DisplayName => $"Auto {this.Id}";

        private readonly Thread CarThread;
        private readonly Crossroad crossroad;

        public Car(int id, DIRECTION direction, Crossroad crossroad)
        {
            this.Id = id;
            this.Direction = direction;
            this.crossroad = crossroad;
            this.Status = STATUS.WAITING;
            this.CarThread = new Thread(Drive) { IsBackground = true};
        }

        public void StartDriving()
        {
            CarThread.Start();
        }

        private void Drive()
        {
            this.Status = STATUS.PREPARE;
            Random rand = new Random();
            int driveTime = rand.Next(1000, 10000);
            Thread.Sleep(driveTime);

            this.Status = STATUS.WAITING;
            this.crossroad.Cross(this);

            switch (this.Direction)
            {
                case DIRECTION.NORTH: this.Direction = DIRECTION.SOUTH; break;
                case DIRECTION.EAST: this.Direction = DIRECTION.WEST; break;
                case DIRECTION.SOUTH: this.Direction = DIRECTION.NORTH; break;
                case DIRECTION.WEST: this.Direction = DIRECTION.EAST; break;
            }

            this.Status = STATUS.FINISHED;
        }

        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}