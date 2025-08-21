using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Threading.Tasks;
using UnityEngine.Events;
using System.Data;

namespace EpipeCore
{
    public class EpipeMessenger : MonoBehaviour
    {
        public UnityEvent OnConnect;

        public string EmailAddress;
        public string PrivateKey;
        public string HeadName;

        public bool ConnectAtStart;

        [HideInInspector]
        public bool ConnectionStatus;

        protected Epipe EpipeInstance;

        protected virtual void Start()
        {
            if(ConnectAtStart)
                Initilize();
        }

        public void Initilize()
        {
            try
            {
                EpipeInstance = new Epipe(EmailAddress, PrivateKey, HeadName);

                ConnectionStatus = true;
                OnConnect.Invoke();
            }
            catch (Exception e)
            {
                Debug.LogError("Connection failed. " + e.Message);
            }
        }

        public virtual void SendMessageEpipe(string Message,string Title,string ReciverHeadName)
        {
            EpipeInstance.SendMessage(Message, Title, ReciverHeadName);
        }
        public virtual List<OpenPop.Mime.Message> GetMessages()
        {
            List<OpenPop.Mime.Message> mess = new List<OpenPop.Mime.Message>();

            try
            {
                mess = EpipeInstance.GetAllMessages();
            }
            catch (Exception ex)
            {
                Debug.Log(ex.Message);
            }

            return mess;

        }
    }
}
