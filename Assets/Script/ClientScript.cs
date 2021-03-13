using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.IO;

public class ClientScript : MonoBehaviour
{
    static string ip = "127.0.0.1";
    static int port = 8080;
    
    byte[] data = new byte[4096];

    IPEndPoint ipEP = new IPEndPoint(IPAddress.Parse(ip), port);
    Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

    bool canReceiveMessage;
    string message;

    private void Start()
    {
        canReceiveMessage = false;
    }

    public string ReceivedMessages()
    {
        if (canReceiveMessage)
            message = Encoding.ASCII.GetString(data, 0, data.Length);
        return message;
    }

    public void SendMessages(string mess)
    {
        data = Encoding.ASCII.GetBytes(mess);
        socket.SendTo(data, data.Length, SocketFlags.None, ipEP);
        canReceiveMessage = true;
    }

    public void Login(string username, string pass)
    {
        data = Encoding.ASCII.GetBytes("username" + username);
        socket.SendTo(data, data.Length, SocketFlags.None, ipEP);
        data = Encoding.ASCII.GetBytes("password" + pass);
        socket.SendTo(data, data.Length, SocketFlags.None, ipEP);
    }
}
