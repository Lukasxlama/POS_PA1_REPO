using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetworkLib
{
    public interface NetworkListener<T>
    {
        public void OnDebug(string msg, Transfer<T> transfer);
        public void OnMessage(T msg, Transfer<T> transfer);
        public void OnDisconnect(Transfer<T> transfer);
    }
}
