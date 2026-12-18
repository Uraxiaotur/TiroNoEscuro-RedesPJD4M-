using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Collections.Generic;
using System.Globalization;

public class UdpServer : MonoBehaviour
{
    UdpClient server;
    IPEndPoint anyEP;
    Thread receiveThread;
    Dictionary<string, int> clientIds = new Dictionary<string, int>();
    int nextId = 0;
    public List<int> idList = new List<int>();

    public bool gameStarted = false;

    void Start()
    {
        server = new UdpClient(5001);
        anyEP = new IPEndPoint(IPAddress.Any, 0);
        receiveThread = new Thread(ReceiveData);
        receiveThread.Start();
        Debug.Log("Servidor iniciado na porta 5001");
    }

    void Update()
    {
        if (idList.Count == 2 && !gameStarted)
        {
            string broadcast = "START:";
            gameStarted = true;
            Debug.Log(broadcast);
            byte[] bdata = Encoding.UTF8.GetBytes(broadcast);
            
            foreach (var kvp in clientIds)
            {
                var part = kvp.Key.Split(':');
                IPEndPoint ep = new IPEndPoint(IPAddress.Parse(part[0]), int.Parse(part[1]));
                server.Send(bdata, bdata.Length, ep);
            }
        }
    }

    void ReceiveData()
    {
        while (true)
        {
            byte[] data = server.Receive(ref anyEP);
            string msg = Encoding.UTF8.GetString(data);
            string key = anyEP.Address + ":" + anyEP.Port;

            if (!clientIds.ContainsKey(key))
            {
                clientIds[key] = nextId++; //Pegar o id e verificar se ele já tá na lista
                idList.Add(clientIds[key]);
                string assignMsg = "ASSIGN:" + clientIds[key];
                server.Send(Encoding.UTF8.GetBytes(assignMsg), assignMsg.Length, anyEP);
            }

            int id = clientIds[key];
            if (msg.StartsWith("POS:"))
            {
                string coords = msg.Substring(4);
                string[] parts = coords.Split(';');
                string broadcast = "POS:" + id + ";" + parts[0] + ";" + parts[1] + ";" + parts[2];
                Debug.Log(broadcast);
                byte[] bdata = Encoding.UTF8.GetBytes(broadcast);

                foreach (var kvp in clientIds)
                {
                    var part = kvp.Key.Split(':');
                    IPEndPoint ep = new IPEndPoint(IPAddress.Parse(part[0]), int.Parse(part[1]));
                    server.Send(bdata, bdata.Length, ep);
                }
            }

            if (msg.StartsWith("BPOS:"))
            {
                string coords = msg.Substring(5);
                string[] parts = coords.Split(';');
                string x = parts[1];
                string y = parts[2];
                string z = parts[3];
                
                string dirX = parts[4];
                string dirY = parts[5];

                string broadcast = $"BPOS: {id}; {x}; {y}; {z}; {dirX}; {dirY}";
                byte[] bdata = Encoding.UTF8.GetBytes(broadcast);
                
                foreach (var kvp in clientIds)
                {
                    var part = kvp.Key.Split(':');
                    IPEndPoint ep = new IPEndPoint(IPAddress.Parse(part[0]), int.Parse(part[1]));
                    server.Send(bdata, bdata.Length, ep);
                }
            }
            
            if (msg.StartsWith("DEAD:"))
            {
                string[] parts = msg.Substring(5).Split(';');

                string boardcast = $"DEAD: {parts[0]}";
                byte[] bdata = Encoding.UTF8.GetBytes(boardcast);

                foreach (var kvp in clientIds)
                {
                    var part = kvp.Key.Split(':');
                    IPEndPoint ep = new IPEndPoint(IPAddress.Parse(part[0]), int.Parse(part[1]));
                    server.Send(bdata, bdata.Length, ep);
                }
            }

            if (msg.StartsWith("RGUN:"))
            {
                string[] parts = msg.Substring(5).Split(';');
                string arrayPosition = parts[0];
                string gunID = parts[1];
                string newGunID = parts[2];
                
                string broadcast = $"RGUN: {id}; {arrayPosition}; {gunID}; {newGunID}";
                byte[] bdata = Encoding.UTF8.GetBytes(broadcast);
                
                foreach (var kvp in clientIds)
                {
                    var part = kvp.Key.Split(':');
                    IPEndPoint ep = new IPEndPoint(IPAddress.Parse(part[0]), int.Parse(part[1]));
                    server.Send(bdata, bdata.Length, ep);
                }
            }

            if (msg.StartsWith("MAP:"))
            {
                string[] parts = msg.Substring(4).Split(';');
                string mapID = parts[0];
                
                string broadcast = $"MAP: {mapID};";
                byte[] bdata = Encoding.UTF8.GetBytes(broadcast);
                
                foreach (var kvp in clientIds)
                {
                    var part = kvp.Key.Split(':');
                    IPEndPoint ep = new IPEndPoint(IPAddress.Parse(part[0]), int.Parse(part[1]));
                    server.Send(bdata, bdata.Length, ep);
                }
            }

            if (msg.StartsWith("QUIT:"))
            {
                string quitMsg = msg.Substring(5);
                string[] parts = quitMsg.Split(' ');
                int idToRemove = int.Parse(parts[0]);

                Debug.Log($"Client {idToRemove} quit");
                clientIds.Remove(idToRemove.ToString());
            }
        }
    }
    
    void OnApplicationQuit()
    {
        receiveThread.Abort();
        server.Close();
    }
}
