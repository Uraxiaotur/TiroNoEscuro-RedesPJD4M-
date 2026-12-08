using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ObjectPoolManager : MonoBehaviour
{
    [Header("Player Bullets")]
    public static ObjectPoolManager Instance;
    private ObjectPool<GameObject> playerBullets;
    public GameObject playerBulletPrefab;

    [Header("Enemy Bullets")]
    private ObjectPool<GameObject> enemyBullet;
    public GameObject enemyBulletPrefab;

    public Dictionary<string, ObjectPool<GameObject>> bulletPools;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        bulletPools = new Dictionary<string, ObjectPool<GameObject>>();

        playerBullets = new ObjectPool<GameObject>(CreatePlayerBullet, GetObject, ReleaseObject, DestroyObject, true, 100, 1000);
        bulletPools.Add("PlayerBullets", playerBullets);

        enemyBullet = new ObjectPool<GameObject>(CreatEnemyCommonBullet, GetObject, ReleaseObject, DestroyObject, true, 100, 1000);
        bulletPools.Add("EnemyCommonBullets", enemyBullet);
    }

    #region BulletsCreates

    private GameObject CreatePlayerBullet()
    {
        GameObject pooledObject = Instantiate(playerBulletPrefab, transform);
        pooledObject.SetActive(false);
        return pooledObject;
    }

    private GameObject CreatEnemyCommonBullet()
    {
        GameObject pooledObject = Instantiate(enemyBulletPrefab, transform);
        pooledObject.SetActive(false);
        return pooledObject;
    }
    #endregion

    public void GetObject(GameObject pooledObject)
    {
        pooledObject.SetActive(true);
    }

    public void ReleaseObject(GameObject pooledObject)
    {
        pooledObject.SetActive(false);
    }

    public void DestroyObject(GameObject pooledObject)
    {
        Destroy(pooledObject);
    }
}
