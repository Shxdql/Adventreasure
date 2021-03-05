
using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace GameServer
{
    class Server
    {
        public int port = 8080;
        public Thread thread;

        public void Start()
        {
            thread = new Thread(StartListen);
            thread.Start();
        }

        public void StartListen()
        {
            UdpClient listener = new UdpClient(port);

            IPEndPoint ipEP = new IPEndPoint(IPAddress.Any, port);

            while(true)
            {
                Console.WriteLine("Waiting for message");
                byte[] data = listener.Receive(ref ipEP);

                Console.WriteLine("Received message from " + ipEP);
                string message = Encoding.ASCII.GetString(data, 0, data.Length);
                Console.WriteLine(message);

                IPEndPoint sender = new IPEndPoint(IPAddress.Any, 0);
                data = Encoding.ASCII.GetBytes(message);
                listener.Send(data, data.Length, sender);
            }
        }
    }
}
