using System;
using System.Threading;

namespace Kreuzung
{
    public class Crossroad
    {
        private static readonly Lazy<Crossroad> _instance = new Lazy<Crossroad>(() => new Crossroad());

        private readonly object lockObject = new object();

        protected Crossroad() {}

        public static Crossroad Instance => _instance.Value;

        public virtual void Cross(Car car)
        {
            lock (lockObject)
            {
                car.Status = STATUS.DRIVING;
                Thread.Sleep(1000);
            }
        }
    }
}