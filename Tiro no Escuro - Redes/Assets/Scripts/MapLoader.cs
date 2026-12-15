using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class MapLoader : MonoBehaviour
{
    public GameObject[] levels;
    public static MapLoader Instance;
    public int mapID;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void LoadMap()
    {
        int mapId = Random.Range(0, levels.Length);
        
        Instantiate(levels[mapId], new Vector3(0, 0, 0), Quaternion.identity);
        GameOM.SetMapLoaded(mapId);
        mapID = mapId;
    }

    public void ReceiveMap(int mapID)
    {
        Instantiate(levels[mapID], new Vector3(0, 0, 0), Quaternion.identity);
    }
}
