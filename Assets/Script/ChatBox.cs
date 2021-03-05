using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChatBox : MonoBehaviour
{
    [SerializeField] InputField field;

    [SerializeField] Text text;

    [SerializeField] ClientScript clientScript;

    [HideInInspector] public string message;

    public void SendMessages()
    {
        message = field.text;
        clientScript.SendMessages(message);
    }

    private void Update()
    {
        text.text = clientScript.ReceivedMessages();
    }
}
