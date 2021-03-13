using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChatBox : MonoBehaviour
{
    [SerializeField] InputField message, username, password;

    [SerializeField] Text text;

    [SerializeField] ClientScript clientScript;

    public void SendMessages()
    {
        clientScript.SendMessages(message.text);
    }

    public void Login()
    {
        clientScript.Login(username.text, password.text);
    }

    private void Update()
    {
        text.text = clientScript.ReceivedMessages();
    }
}
