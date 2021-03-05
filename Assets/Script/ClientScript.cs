using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System;
using System.Text;

public class ClientScript : MonoBehaviour
{
    static string ip = "127.0.0.1";
    static int port = 8080;
    
    byte[] data = new byte[4096];
    int recv;
    string message;

    IPEndPoint ipEP = new IPEndPoint(IPAddress.Parse(ip), port);
    static IPEndPoint sender = new IPEndPoint(IPAddress.Any, 0);
    Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

    public string ReceivedMessages()
    {
        string mess;
        mess = Encoding.ASCII.GetString(data, 0, data.Length);
        return mess;
    }

    public void SendMessages(string mess)
    {
        data = Encoding.ASCII.GetBytes(mess);
        socket.SendTo(data, data.Length, SocketFlags.None, ipEP);
    }
}
