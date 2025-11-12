using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Kreuzung
{
    public class LargeCrossroad : Crossroad
    {
        private readonly object northSouthLock = new object();
        private readonly object eastWestLock = new object();

        private readonly object directionLock = new object();
        private bool northSouthActive = false;

        public override void Cross(Car car)
        {
            if (car.Direction == DIRECTION.NORTH || car.Direction == DIRECTION.SOUTH)
            {
                lock (northSouthLock)
                {
                    lock (directionLock)
                    {
                        while (northSouthActive == false && Monitor.IsEntered(eastWestLock))
                        {
                            Monitor.Wait(directionLock);
                        }

                        northSouthActive = true;
                    }

                    car.Status = STATUS.DRIVING;
                    Thread.Sleep(1000);
                    car.Status = STATUS.FINISHED;

                    lock (directionLock)
                    {
                        northSouthActive = false;
                        Monitor.PulseAll(directionLock);
                    }
                }
            }

            else
            {
                lock (eastWestLock)
                {
                    lock (directionLock)
                    {
                        while (northSouthActive == true && Monitor.IsEntered(northSouthLock))
                        {
                            Monitor.Wait(directionLock);
                        }
                    }

                    car.Status = STATUS.DRIVING;
                    Thread.Sleep(1000);
                    car.Status = STATUS.FINISHED;

                    lock (directionLock)
                    {
                        Monitor.PulseAll(directionLock);
                    }
                }
            }
        }
    }
}
