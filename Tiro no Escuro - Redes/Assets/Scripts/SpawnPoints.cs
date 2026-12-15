using System.Collections;
using UnityEngine;

public class SpawnPoints : MonoBehaviour
{
    public Transform[] spawnPoints;

    public PlayerClient playerClient;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerClient = GameObject.Find("Client").GetComponent<PlayerClient>();
    }

    void OnEnable()
    {
        GameOM.OnGameStarted += SetSpawnPoint;
    }

    void OnDisable()
    {
        GameOM.OnGameStarted -= SetSpawnPoint;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SetSpawnPoint()
    {
        StartCoroutine(WaitMapLoad());
        if (playerClient.myId == 0)
        {
            playerClient.localPlayer.transform.position = spawnPoints[0].position;
        }
        else if (playerClient.myId == 1)
        {
            playerClient.localPlayer.transform.position = spawnPoints[1].position;
        }
    }

    IEnumerator WaitMapLoad()
    {
        yield return new WaitForSeconds(2);
    }
}
