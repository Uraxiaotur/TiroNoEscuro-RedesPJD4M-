using System;
using UnityEngine;

public class HealthUI : MonoBehaviour
{
    public GameObject[] healthIcons;

    private void OnEnable()
    {
        GameOM.OnDamaged += ChangeHealth;
        GameOM.OnDeath += RestartHealth;
    }

    private void OnDisable()
    {
        GameOM.OnDamaged -= ChangeHealth;
        GameOM.OnDeath -= RestartHealth;
    }

    void ChangeHealth(int health)
    {
        for (int i = 0; i < healthIcons.Length; i++)
        {
            if  (i < health)
            {
                healthIcons[i].SetActive(true);
            }
            else
            {
                healthIcons[i].SetActive(false);
            }
        }
    }

    public void RestartHealth(string player)
    {
        for (int i = 0; i < healthIcons.Length; i++)
        {
            healthIcons[i].SetActive(true);
        }
    }
}
