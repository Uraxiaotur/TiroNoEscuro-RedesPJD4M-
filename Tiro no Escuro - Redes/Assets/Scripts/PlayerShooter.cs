using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooter : MonoBehaviour
{
    [SerializeField] private GameObject arma;
    [SerializeField] private Transform[] firePoints;
    [SerializeField] private GunTypes currentGun; 
    [SerializeField] public float fireRate = 0.5f;

    private float nextFireTime = 0f;
    private bool shooting;
    private Vector3 mousePos;

    void Start()
    {
        mousePos = Camera.main.WorldToScreenPoint(Input.mousePosition);
    }

    // Update is called once per frame
    void Update()
    {
        nextFireTime -= Time.deltaTime;
        Shoot();
        ChangeGunStats();
    }

    public void Atirar(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            shooting = true;
        }
        else if (context.canceled)
        {
            shooting = false;
        }
    }

    public void MudarArma(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            ChangeGunStats();
        }
    }

    void Shoot()
    {
        if (nextFireTime <= 0f && shooting)
        {
            if (currentGun.gunName == "Pistola")
            {
                GameObject bullet = ObjectPoolManager.Instance.playerBullets.Get();

                bullet.transform.rotation = firePoints[0].rotation;
                bullet.transform.position = firePoints[0].position;

                bullet.GetComponent<BulletPhysics>().SetDirection(firePoints[0].right);

                bullet.SetActive(true);
                nextFireTime = fireRate;
            }
            else if (currentGun.gunName == "Espingarda")
            {

                for (int i = 0; i <= 3; i++)
                {
                    GameObject bullet = ObjectPoolManager.Instance.playerBullets.Get();

                    int gunSpread = Random.Range(0, firePoints.Length);

                    bullet.transform.rotation = firePoints[gunSpread].rotation;
                    bullet.transform.position = firePoints[gunSpread].position;

                    bullet.GetComponent<BulletPhysics>().SetDirection(firePoints[gunSpread].right);

                    bullet.SetActive(true);
                    nextFireTime = fireRate;
                }
            }
            else if (currentGun.gunName == "Metralhadora")
            {
                GameObject bullet = ObjectPoolManager.Instance.playerBullets.Get();

                int gunSpread = Random.Range(0, firePoints.Length + 1);

                bullet.transform.rotation = firePoints[gunSpread].rotation;
                bullet.transform.position = firePoints[gunSpread].position;

                bullet.GetComponent<BulletPhysics>().SetDirection(firePoints[gunSpread].right);

                bullet.SetActive(true);
                nextFireTime = fireRate;
            }
        }
    }

    private void ChangeGunStats()
    {
        SpriteRenderer armaSr = arma.GetComponent<SpriteRenderer>();
        armaSr.sprite = currentGun.gunSprite;

        fireRate = currentGun.gunFireRate;
    }
}
