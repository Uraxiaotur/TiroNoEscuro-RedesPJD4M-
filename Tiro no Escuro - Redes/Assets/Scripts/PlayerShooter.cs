using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooter : MonoBehaviour
{
    [SerializeField] public GameObject arma;
    [SerializeField] private Transform[] firePoints;
    [SerializeField] public GunTypes currentGun; 
    [SerializeField] public float fireRate = 0.5f;

    private float nextFireTime = 0f;
    int newGunArrayPosition;
    private GunTypes oldGun;
    private bool shooting;
    private bool collectingGun;
    private Vector3 mousePos;
    public GameObject[] client;
    private bool changingGun;

    void Start()
    {
        mousePos = Camera.main.WorldToScreenPoint(Input.mousePosition);
        client = GameObject.Find("Client").GetComponent<PlayerClient>().armas;
    }

    // Update is called once per frame
    void FixedUpdate()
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

    public void ChangeGun(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            collectingGun = true;
        }
        else if(context.canceled)
        {
            collectingGun = false;
        }
    }

    public void Shoot()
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

                GameOM.SendBulletFired(bullet.transform.position, bullet.transform.rotation.z, firePoints[0].right);
            }
            else if (currentGun.gunName == "Espingarda")
            {
                for (int i = 0; i <= 3; i++)
                {
                    StartCoroutine(MultipleShots());
                }

                nextFireTime = fireRate;
            }
            else if (currentGun.gunName == "Metralhadora")
            {
                GameObject bullet = ObjectPoolManager.Instance.playerBullets.Get();

                int gunSpread = Random.Range(0, firePoints.Length);

                bullet.transform.rotation = firePoints[gunSpread].rotation;
                bullet.transform.position = firePoints[gunSpread].position;

                bullet.GetComponent<BulletPhysics>().SetDirection(firePoints[gunSpread].right);

                bullet.SetActive(true);
                nextFireTime = fireRate;
                GameOM.SendBulletFired(bullet.transform.position, bullet.transform.rotation.z, firePoints[gunSpread].right);
            }
        }
    }

    private IEnumerator MultipleShots()
    {
        GameObject bullet = ObjectPoolManager.Instance.playerBullets.Get();

        int gunSpread = Random.Range(0, firePoints.Length);

        bullet.transform.rotation = firePoints[gunSpread].rotation;
        bullet.transform.position = firePoints[gunSpread].position;

        bullet.GetComponent<BulletPhysics>().SetDirection(firePoints[gunSpread].right);
        bullet.SetActive(true);

        yield return new WaitForSecondsRealtime(0.1f);
        GameOM.SendBulletFired(bullet.transform.position, bullet.transform.rotation.z, firePoints[gunSpread].right);
    }
    private void ChangeGunStats()
    {
        SpriteRenderer armaSr = arma.GetComponent<SpriteRenderer>();
        armaSr.sprite = currentGun.gunSprite;

        fireRate = currentGun.gunFireRate;
    }

    private IEnumerator ChangeOldGun(GameObject groundGun)
    {
        oldGun = currentGun;
        yield return new WaitForSeconds(0.1f);
        currentGun = groundGun.GetComponent<GunCollectable>().gunType;
        yield return new WaitForSeconds(0.1f);

        groundGun.GetComponent<GunCollectable>().GunPickedUp(oldGun);
        changingGun = false;
    }

    private void OnTriggerStay2D(Collider2D coll)
    {
        if (coll.CompareTag("Arma") && collectingGun && !changingGun)
        {
            changingGun = true;
            StartCoroutine(ChangeOldGun(coll.gameObject));

            GunCollectable gunType = coll.gameObject.GetComponent<GunCollectable>();

           
            for (int i = 0; i <= client.Length; i++)
            {
                if (arma.name == coll.name)
                {
                    newGunArrayPosition = i;
                }
            }

            GameOM.CollectGun(newGunArrayPosition, currentGun.gunID, gunType.gunType.gunID);
            ChangeGunStats();
        }
    }
}
