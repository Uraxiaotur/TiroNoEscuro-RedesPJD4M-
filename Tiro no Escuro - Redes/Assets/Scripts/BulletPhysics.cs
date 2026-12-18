using System.Collections;
using UnityEngine;

public class BulletPhysics : MonoBehaviour
{
    public float speed = 10f;
    public Vector3 direction;
    public float lifetime;
    public ParticleSystem hitEffect;

    Rigidbody2D rb => GetComponent<Rigidbody2D>();
    Collider2D coll => GetComponent<Collider2D>();
    SpriteRenderer sr => GetComponent<SpriteRenderer>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr.enabled = true;
        coll.enabled = true;
        rb.bodyType = RigidbodyType2D.Kinematic;
        DisableTimer(lifetime);
        rb.linearVelocity = direction * speed;
    }

    public void SetDirection(Vector3 dir)
    {
        direction = dir.normalized;
    }

    // Update is called once per frame
    void Update()
    {
        if (rb && rb.bodyType != RigidbodyType2D.Static)
        {
            rb.linearVelocity = direction * speed;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            collision.GetComponent<Animator>().SetTrigger("hurt");
            sr.enabled = false;
            hitEffect.Play();
            coll.enabled = false; 
            rb.bodyType = RigidbodyType2D.Static;
            StartCoroutine(DisableTimer(0.3f));
            //Ativar evento de dano no inimigo
        }
        else if (collision.CompareTag("Parede"))
        {
            sr.enabled = false;
            hitEffect.Play();
            coll.enabled = false;
            rb.bodyType = RigidbodyType2D.Static;
            StartCoroutine(DisableTimer(0.3f));
            //Ativar evento de bala sumindo na parede
        }
    }

    public IEnumerator DisableTimer(float lifetime)
    {
        yield return new WaitForSeconds(lifetime);
        gameObject.SetActive(false);
    }
}
