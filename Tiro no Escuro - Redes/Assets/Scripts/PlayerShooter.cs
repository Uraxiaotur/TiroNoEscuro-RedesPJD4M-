using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooter : MonoBehaviour
{
    [SerializeField] private Transform firePoint;
    [SerializeField] private Transform weaponHolder;
    [SerializeField] public float fireRate = 0.5f;

    private float nextFireTime = 0f;
    private bool shooting;

    // Update is called once per frame
    void Update()
    {
        nextFireTime -= Time.deltaTime;
        Shoot();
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

    void Shoot()
    {
        if (nextFireTime <= 0f && shooting)
        {
            GameObject bullet = ObjectPoolManager.Instance.playerBullets.Get();

            bullet.transform.rotation = firePoint.rotation;
            bullet.transform.position = firePoint.position;

            if (weaponHolder.localScale.y == -1)
            {
                bullet.transform.position = new Vector3(firePoint.position.x, firePoint.position.y + 0.5f, firePoint.position.z);
            }
            if (weaponHolder.rotation.z > 90f && weaponHolder.rotation.z < 180f)
            {
                bullet.transform.position = new Vector3(firePoint.position.x + 0.5f, firePoint.position.y - 0.5f, firePoint.position.z);
            }
            if (weaponHolder.rotation.z > 180f && weaponHolder.rotation.z < 270f)
            {
                bullet.transform.position = new Vector3(firePoint.position.x - 0.5f, firePoint.position.y + 0.5f, firePoint.position.z);
            }

            bullet.GetComponent<BulletPhysics>().SetDirection(firePoint.right);
           

            bullet.SetActive(true);
            nextFireTime = fireRate;
        }
    }
}
