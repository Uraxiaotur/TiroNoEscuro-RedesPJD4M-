using UnityEngine;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading;
using System.Globalization;
using UnityEngine.Pool;
using UnityEngine.UI;
using System.Collections;

public class PlayerClient : MonoBehaviour
{
    UdpClient client;
    Thread receiveThread;
    IPEndPoint serverEP;
    public int myId = -1;
    public string serverIP;

    [Header ("Informações Player Local")]
    public GameObject localPlayer;
    Rigidbody2D localRb;

    public GameObject localGun;
    public PlayerShooter pS;
    
    [Header ("Informações Player Remoto")]
    public GameObject remotePlayer;
    public GameObject remoteGun;
    public Sprite[] gunSprites;
    public SpriteRenderer remoteGunSr;
    public Transform remoteFirePoint;

    [Header("Armas pelo mapa")] 
    public Sprite[] armasSprites;
    public GameObject[] armas;
    public GunTypes[] gunTypes;
    private GameObject[] armasStartType;
    
    //Estatisticas remotePlayer
    private float rX;
    private float rY;
    private float rZ;
    
    //Estatisticas das balas
    private float bX;
    private float bY;
    private float bZ;
    private int fired;

    //Direções das balas
    private float bDirX;
    private float bDirY;
    
    //Estatisticas da partida
    public bool isGameStarted = false;
    public int mapID = -1;
    public bool playerDead = false;
    public int winnerPlayerID = -1;

    //Se alguma arma do mapa mudou
    public int gunChanged = 0;
    private int gunEntity;
    private GunTypes oldGun;
    private GunTypes newGunType;

    //Textos de vitória
    public Text victoryText;
    public bool remotePlayerDied;
    public bool localPlayerDied;

    void OnEnable()
    {
        GameOM.OnBulletFired += SendBulletMessage;
        GameOM.OnGunCollected += ChangeRemoteGun;
        GameOM.OnDeath += SendDeathMessage;
        GameOM.OnBulletSpawned += SpawnBullet;
    }

    void OnDisable()
    {
        GameOM.OnBulletFired -= SendBulletMessage;
        GameOM.OnGunCollected -= ChangeRemoteGun;
        GameOM.OnDeath -= SendDeathMessage;
        GameOM.OnBulletSpawned -= SpawnBullet;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        client = new UdpClient();
        serverEP = new IPEndPoint(IPAddress.Parse(serverIP), 5001);
        client.Connect(serverEP);
        receiveThread = new Thread(ReceiveData);
        receiveThread.Start();
        client.Send(Encoding.UTF8.GetBytes("HELLO"), 5);
        
        armas = GameObject.FindGameObjectsWithTag("Arma");
        localRb = localPlayer.GetComponent<Rigidbody2D>();
        localRb.bodyType = RigidbodyType2D.Static;

        if (myId == 0)
        {
            localPlayer.transform.position = GameObject.Find("SpawnPoint1").transform.position;

            isGameStarted = false;
        }
        else if (myId == 1)
        {
            localPlayer.transform.position = GameObject.Find("SpawnPoint2").transform.position;

            isGameStarted = false;
        }

        armasStartType = armas;
    }

    // Update is called once per frame
    void Update()
    {
        //Posição do player remoto e da rotação da arma dele
        string msg = "POS:" + localPlayer.transform.position.x.ToString("F2", CultureInfo.InvariantCulture) 
                     + ";" + localPlayer.transform.position.y.ToString("F2", CultureInfo.InvariantCulture) + ";" 
                     + localGun.transform.rotation.eulerAngles.z.ToString("F2", CultureInfo.InvariantCulture);
        client.Send(Encoding.UTF8.GetBytes(msg), msg.Length);
        
        remotePlayer.transform.position = Vector3.Lerp(remotePlayer.transform.position, new Vector3(rX, rY, -2), Time.deltaTime * 10f);
        remoteGun.transform.rotation = Quaternion.Euler(0, 0, rZ);

        if (fired > 0)
        {
            GameOM.SpawnBullet(bX, bY, bZ, bDirX, bDirY);
            fired -= 1;
        }

        if (isGameStarted && myId == 0)
        {
            localPlayer.transform.position = GameObject.Find("SpawnPoint1").transform.position;
            localRb.bodyType = RigidbodyType2D.Dynamic;
            localRb.constraints = RigidbodyConstraints2D.FreezeRotation;

            isGameStarted = false;
        }
        else if (isGameStarted && myId == 1)
        {
            localPlayer.transform.position = GameObject.Find("SpawnPoint2").transform.position;
            localRb.bodyType = RigidbodyType2D.Dynamic;
            localRb.constraints = RigidbodyConstraints2D.FreezeRotation;

            isGameStarted = false;
        }

        if (gunChanged == 1)
        {
            armas[gunEntity].GetComponent<GunCollectable>().gunType = oldGun;
            remoteGunSr.sprite = gunTypes[newGunType.gunID].gunSprite;
            gunChanged = 0;
        }

        if (remotePlayerDied && winnerPlayerID != -1)
        {
            remotePlayerDied = false;
            localPlayerDied = false;
            StartCoroutine(RestartPosition());
            winnerPlayerID = -1;
        }
        else if (localPlayerDied && winnerPlayerID != -1)
        {
            remotePlayerDied = false;
            localPlayerDied = false;
            StartCoroutine(RestartPosition());
            winnerPlayerID = -1;
        }

        if (isGameStarted)
        {
            localPlayerDied = false;
            remotePlayerDied = false;
            winnerPlayerID = -1;
            StopAllCoroutines();
        }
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

            if (msg.StartsWith("START:"))
            {
                Debug.Log("[Cliente] Partida iniciada!");
                isGameStarted = true;
            }

            if (msg.StartsWith("POS:"))
            {
                string[] parts = msg.Substring(4).Split(';');
                if (parts.Length == 4)
                {
                    int id = int.Parse(parts[0]);
                    if (id != myId)
                    {
                        float playerX = float.Parse(parts[1], CultureInfo.InvariantCulture);
                        float playerY = float.Parse(parts[2], CultureInfo.InvariantCulture);
                        rX = playerX;
                        rY = playerY;

                        float gunZ = float.Parse(parts[3], CultureInfo.InvariantCulture);
                        rZ = gunZ;
                    }
                }
            }
            
            if (msg.StartsWith("RGUN:"))
            {
                string[] parts = msg.Substring(5).Split(';');

                int id = int.Parse(parts[0]);

                if (id != myId)
                {
                    gunEntity = int.Parse(parts[1]);

                    Debug.Log($"{parts[0]}, {parts[1]}, {parts[2]}, {parts[3]}");

                    oldGun = gunTypes[int.Parse(parts[2])];
                    newGunType = gunTypes[int.Parse(parts[3])];
                    gunChanged = 1;
                }
            }
            
            if (msg.StartsWith("DEAD:"))
            {
                string[] parts = msg.Substring(5).Split(';');
                
                Debug.Log($"Player {parts[0]} died, restarting match");
                
                if (int.Parse(parts[0]) == 0 && winnerPlayerID == -1)
                {
                    winnerPlayerID = 1;
                    localPlayerDied = true;
                }
                else if (int.Parse(parts[0]) == 1 && winnerPlayerID == -1)
                {
                    winnerPlayerID = 0;
                    remotePlayerDied = true;
                }
            }

            if (msg.StartsWith("BPOS:"))
            {
                string[] parts = msg.Substring(5).Split(';');

                int id = int.Parse(parts[0]);
                if (id != myId)
                {
                    float x = float.Parse(parts[1], CultureInfo.InvariantCulture);
                    float y = float.Parse(parts[2], CultureInfo.InvariantCulture);
                    float z = float.Parse(parts[3], CultureInfo.InvariantCulture);
                    
                    float dirX = float.Parse(parts[4], CultureInfo.InvariantCulture);
                    float dirY = float.Parse(parts[5], CultureInfo.InvariantCulture);

                    bX = x;
                    bY = y;
                    bZ = z;
                    
                    bDirX = dirX;
                    bDirY = dirY;

                    fired += 1;
                }
            }

            if (msg.StartsWith("MAP:"))
            {
                string[] parts = msg.Substring(4).Split(';');
                int id = int.Parse(parts[0]);
                //MapLoader.Instance.ReceiveMap(id);
            }
        }
    }

    void SendBulletMessage(Vector3 position, float rotation, Vector3 direction)
    {
        string msg = "BPOS:" + myId + ";" + position.x.ToString("F4", CultureInfo.InvariantCulture) + ";" + position.y.ToString("F4", CultureInfo.InvariantCulture) +
            ";" + rotation.ToString("F4", CultureInfo.InvariantCulture)
            + ";" + direction.x.ToString("F4", CultureInfo.InvariantCulture) + ";" + direction.y.ToString("F4", CultureInfo.InvariantCulture);
        client.Send(Encoding.UTF8.GetBytes(msg), msg.Length);
        StartCoroutine(WaitForNewBulletPosition());
    }

    void ChangeRemoteGun(int position, int gunID, int newGunID) //Muda a arma do jogador na tela do outro
    {
        string msg = "RGUN:" + position.ToString(CultureInfo.InvariantCulture) + ";" + 
            gunID.ToString(CultureInfo.InvariantCulture) + ";" + newGunID.ToString(CultureInfo.InvariantCulture);
        client.Send(Encoding.UTF8.GetBytes(msg), msg.Length);
    }

    void SendDeathMessage(string playerID)
    {
        if (winnerPlayerID == -1)
        {
            string msg = "DEAD:" + playerID;
            client.Send(Encoding.UTF8.GetBytes(msg), msg.Length);
            localPlayerDied = false;
            remotePlayerDied = false;
        }
        else
        {
            return;
        }
        
    }

    void SpawnBullet(float x, float y, float z, float dirX, float dirY)
    {
        GameObject bullet = ObjectPoolManager.Instance.enemyBullet.Get();

        if (rZ > 90 || rZ < -90)
        {
            bullet.transform.position = new Vector3(remoteFirePoint.position.x, remoteFirePoint.position.y - 0.2f, -2);
        }
        else if (rZ > 0 && rZ < 90)
        {
            bullet.transform.position = new Vector3(remoteFirePoint.position.x, remoteFirePoint.position.y - 0.2f, -2);
        }
        else
        {
            bullet.transform.position = new Vector3(remoteFirePoint.position.x, remoteFirePoint.position.y, -2);
        }

            
        bullet.transform.rotation = Quaternion.Euler(0, 0, z);
                    
        BulletPhysics bulletPhysics = bullet.GetComponent<BulletPhysics>();
        bulletPhysics.SetDirection(new Vector2(bDirX, bDirY));
                    
        bullet.SetActive(true);
    }

    void OnApplicationQuit()
    {
        string msg = "QUIT:" + myId;
        client.Send(Encoding.UTF8.GetBytes(msg), msg.Length);
    }

    IEnumerator RestartPosition()
    {
        for (int i = 0; i < armas.Length; i++)
        {
            armas[i].GetComponent<GunCollectable>().gunType = armasStartType[i].GetComponent<GunCollectable>().gunType;
        }

        localPlayer.GetComponent<PlayerShooter>().currentGun = gunTypes[0];

        remotePlayerDied = false;
        localPlayerDied = false;

        if (winnerPlayerID == 0)
        {
            victoryText.enabled = true;
            victoryText.text = ("Player 1 venceu");
            winnerPlayerID = -1;
        }
        else if (winnerPlayerID == 1)
        {
            victoryText.enabled = true;
            victoryText.text = ("Player 2 venceu");
            winnerPlayerID = -1;
        }

        yield return new WaitForSeconds(1.5f);

        if (myId == 0)
        {
            localPlayer.transform.position = GameObject.Find("SpawnPoint1").transform.position;
            localRb.bodyType = RigidbodyType2D.Dynamic;
            localRb.constraints = RigidbodyConstraints2D.FreezeRotation;

            GameOM.PlayerDeath("2");
            winnerPlayerID = -1;
        }
        else if (myId == 1)
        {
            localPlayer.transform.position = GameObject.Find("SpawnPoint2").transform.position;
            localRb.bodyType = RigidbodyType2D.Dynamic;
            localRb.constraints = RigidbodyConstraints2D.FreezeRotation;

            GameOM.PlayerDeath("2");
            winnerPlayerID = -1;
        }

        remotePlayer.GetComponent<SpriteRenderer>().enabled = true;

        localPlayer.GetComponent<SpriteRenderer>().enabled = true;

        remotePlayerDied = false;
        localPlayerDied = false;
        victoryText.enabled = false;

    }

    IEnumerator WaitForNewBulletPosition()
    {
        yield return new WaitForSeconds(0.06f);
    }
}
