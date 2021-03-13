using System;
using System.IO;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace GameServer
{
    class Server
    {
        static int port = 8080;
        public Thread thread;
        IPEndPoint sender = new IPEndPoint(IPAddress.Any, 0);
        UdpClient listener = new UdpClient(port);

        string message;
        string[] username, password;

        public void Start()
        {
            username = new string[99];
            password = new string[99];

            thread = new Thread(StartListen);
            thread.Start();

            Console.WriteLine("Server Start\n");
        }

        public void StartListen()
        {
            while (true)
            {
                byte[] data = listener.Receive(ref sender);

                Console.WriteLine("Received message from " + sender);
                if (data.Length > 8)
                {
                    if (Encoding.ASCII.GetString(data, 0, 8) == "username")
                    {
                        Console.WriteLine("Set Username: " + Encoding.ASCII.GetString(data, 8, data.Length - 8));
                    }
                    else if (Encoding.ASCII.GetString(data, 0, 8) == "password")
                    {
                        Console.WriteLine("Set Password: " + Encoding.ASCII.GetString(data, 8, data.Length - 8));
                    }
                    else
                    {
                        message = Encoding.ASCII.GetString(data, 0, data.Length);
                        Console.WriteLine(message);

                        data = Encoding.ASCII.GetBytes(message);
                        listener.Send(data, data.Length, sender);
                    }
                }
                else
                {
                    message = Encoding.ASCII.GetString(data, 0, data.Length);
                    Console.WriteLine(message);

                    data = Encoding.ASCII.GetBytes(message);
                    listener.Send(data, data.Length, sender);
                }
            }
        }
    }
}
