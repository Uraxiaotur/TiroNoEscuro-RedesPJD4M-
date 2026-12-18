using System;
using UnityEngine;

public class GameOM
{
    public static event Action<int> OnDamaged;
    public static void TakeDamage(int health)
    {
        OnDamaged?.Invoke(health);
    }

    public static event Action<string> OnDeath;
    public static void PlayerDeath(string player)
    {
        OnDeath?.Invoke(player);
    }

    public static event Action<Vector3, float, Vector3> OnBulletFired;
    public static void SendBulletFired(Vector3 position, float rotation, Vector3 direction)
    {
        OnBulletFired?.Invoke(position, rotation, direction);
    }

    public static event Action<int, int, int> OnGunCollected;
    public static void CollectGun(int arrayPosition, int gunID, int newGunID)
    {
        OnGunCollected?.Invoke(arrayPosition, gunID, newGunID);
    }

    public static event Action OnGameStarted;
    public static void StartGame()
    {
        OnGameStarted?.Invoke();
    }
    
    public static event Action<int> OnMapLoaded;
    public static void SetMapLoaded(int mapID)
    {
        OnMapLoaded?.Invoke(mapID);
    }
    
    public static event Action<float, float, float, float, float> OnBulletSpawned;
    public static void SpawnBullet(float x, float y, float z, float dirX, float dirY)
    {
        OnBulletSpawned?.Invoke(x, y, z, dirX, dirY);
    }

    public static event Action<int> OnHealthUpdated;
    public static void UpdateHealth(int health)
    { 
        OnHealthUpdated?.Invoke(health); 
    }
}
