using System;
using UnityEngine;

public class GameOM
{
    public static event Action OnDamaged;
    public static void TakeDamage()
    {
        OnDamaged?.Invoke();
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

    public static event Action<Vector3> OnGunCollected;
    public static void CollectGun(Vector3 gunPosition)
    {
        OnGunCollected?.Invoke(gunPosition);
    }

    public static event Action OnGameStarted;
    public static void StartGame()
    {
        OnGameStarted?.Invoke();
    }
}
