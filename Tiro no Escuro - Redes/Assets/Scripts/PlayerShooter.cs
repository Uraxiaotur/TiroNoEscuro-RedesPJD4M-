using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooter : MonoBehaviour
{
    [SerializeField] private Transform firePoint;
    [SerializeField] public float fireRate = 0.5f;
    private float nextFireTime = 0f;

    // Update is called once per frame
    void Update()
    {
        nextFireTime -= Time.deltaTime;
    }

    public void Atirar(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Shoot();
        }
    }

    void Shoot()
    {
        if (nextFireTime <= 0f)
        {
            GameObject bullet = ObjectPoolManager.Instance.playerBullets.Get();
            bullet.transform.position = firePoint.position;
            bullet.transform.rotation = firePoint.rotation;

            bullet.GetComponent<BulletPhysics>().SetDirection(firePoint.right);

            bullet.SetActive(true);
            nextFireTime = fireRate;
        }
    }
}
