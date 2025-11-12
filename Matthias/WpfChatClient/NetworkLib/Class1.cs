using System.Net;
using System.Net.Sockets;
using System.Xml.Serialization;

namespace NetworkLib
{
    public class Transfer<T> 
    {
        TcpClient client;
        StreamReader reader;
        StreamWriter writer;
        XmlSerializer serializer;
        NetworkListener<T> listener;

        public Transfer(TcpClient client, NetworkListener<T> listener)
        {
            this.client = client;
            this.listener = listener;
            reader = new StreamReader(client.GetStream());
            writer = new StreamWriter(client.GetStream());
            serializer = new XmlSerializer(typeof(T));

            ThreadPool.QueueUserWorkItem(p =>
            {
                String msgText = "";
                while (true)
                {
                    String line = reader.ReadLine();
                    msgText += line + "\r\n";

                    if (line.Contains("</" + typeof(T).Name + ">"))
                    {
                        listener.OnDebug(msgText, this);

                        StringReader stringReader = new StringReader(msgText);
                        T m = (T)serializer.Deserialize(stringReader);

                        listener.OnMessage(m, this);

                        msgText = "";
                    }
                }
            });
        }

        public void Send(T msg)
        {
            StringWriter stringWriter = new StringWriter();
            serializer.Serialize(stringWriter, msg);
            String t = stringWriter.ToString();
            listener.OnDebug(t, this);
            writer.WriteLine(t);
            writer.Flush();
        }
    }
}
