using UnityEngine;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading;
using System.Globalization;

public class PlayerClient : MonoBehaviour
{
    UdpClient client;
    Thread receiveThread;
    IPEndPoint serverEP;
    int myId = -1;

    [Header ("Informações Player Local")]
    public GameObject localPlayer;
    public PlayerShooter pS;
    public PlayerHealth pH;


    [Header("Informações Player Remoto")]
    public GameObject remotePlayer;
    public GameObject remoteGun;


    void OnEnable()
    {
        GameOM.OnBulletFired += SendBulletMessage;
    }

    void OnDisable()
    {

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        client = new UdpClient();
        serverEP = new IPEndPoint(IPAddress.Parse("10.57.1.111"), 5001);
        client.Connect(serverEP);
        receiveThread = new Thread(ReceiveData);
        receiveThread.Start();
        client.Send(Encoding.UTF8.GetBytes("HELLO"), 5);
    }

    // Update is called once per frame
    void Update()
    {

    }

    void ReceiveData()
    {
        IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);

        while (true)
        {
            byte[] data = client.Receive(ref remoteEP);
            string msg = Encoding.UTF8.GetString(data);

            if (msg.StartsWith("ASSIGN:"))
            {
                myId = int.Parse(msg.Substring(7));
                Debug.Log("[Cliente] Meu ID = " + myId);
            }
            else if (msg.StartsWith("POS:"))
            {
                string[] parts = msg.Substring(4).Split(';');
                if (parts.Length == 3)
                {
                    int id = int.Parse(parts[0]);
                    if (id != myId)
                    {
                        float playerX = float.Parse(parts[1], CultureInfo.InvariantCulture);
                        float playerY = float.Parse(parts[2], CultureInfo.InvariantCulture);
                        remotePlayer.transform.position = new Vector3(playerX, playerY, -2);

                        float gunZ = float.Parse(parts[1], CultureInfo.InvariantCulture);
                        remoteGun.transform.rotation = Quaternion.Euler(0, 0, gunZ);

                    }
                }
            }
        }
    }

    void SendBulletMessage(Vector3 position, Quaternion rotation, Vector3 direction)
    {
        string msg = "BPOS:" + position.x.ToString("F2", CultureInfo.InvariantCulture) + ";" + position.y.ToString("F2", CultureInfo.InvariantCulture) +
            ";" + rotation.ToString("F2", CultureInfo.InvariantCulture)
            + ";" + direction.x.ToString("F2", CultureInfo.InvariantCulture) + ";" + direction.y.ToString("F2", CultureInfo.InvariantCulture);
        client.Send(Encoding.UTF8.GetBytes(msg), msg.Length);
    }
}
