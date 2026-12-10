using Unity.Burst.Intrinsics;
using UnityEngine;

public class ArmaRotation : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform arma;
    [SerializeField] private float offset;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        HandleAiming();
    }

    private void HandleAiming()
    {
        var dir = Input.mousePosition - Camera.main.WorldToScreenPoint(player.position);
        var angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.eulerAngles = new Vector3(0, 0, angle);

        Vector3 playerToMouseDir = Camera.main.ScreenToWorldPoint(Input.mousePosition) - player.position;
        playerToMouseDir.z = 0f;
        transform.position = player.position + (playerToMouseDir.normalized * offset);

        Vector3 localScale = Vector3.one;

        if (angle > 90f || angle < -90f)
        {
            localScale.y = -1f;
            arma.position = new Vector3(arma.position.x, 0, arma.position.z);
        }
        else
        {
            localScale.y = 1f;
            arma.position = new Vector3(arma.position.x, -0.5f, arma.position.z);
        }

        transform.localScale = localScale;
    }
}
