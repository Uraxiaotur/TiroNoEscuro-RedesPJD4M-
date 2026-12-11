using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int health = 3;
    public ParticleSystem deathParticles;
    public float invincibilityTime = 3f;
    
    private float invincibilityTimer;
    
    private Animator an => GetComponent<Animator>();
    private SpriteRenderer sr => GetComponent<SpriteRenderer>();
    private PlayerController playerController => GetComponent<PlayerController>();
    private PlayerShooter playerShooter => GetComponent<PlayerShooter>();

    [SerializeField] private PlayerClient playerClient;

    void Start()
    {
        playerClient = GameObject.FindGameObjectWithTag("Client").GetComponent<PlayerClient>();
    }
    
    private void Update()
    {
        invincibilityTimer -= Time.deltaTime;
    }

    public void TakeDamage()
    {
        if (health > 0 && invincibilityTimer <= 0)
        {
            an.Play("Hurt");
            health -= 1;
            invincibilityTimer = invincibilityTime;
            GameOM.TakeDamage(health);
        }
        
        if (health <= 0)
        {
            playerController.speed = 0f;
            playerShooter.enabled = false;
            sr.enabled = false;
            
            deathParticles.Play();
            GameOM.PlayerDeath(playerClient.myId.ToString());
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("EnemyBullet"))
        {
            TakeDamage();
        }
    }
}
