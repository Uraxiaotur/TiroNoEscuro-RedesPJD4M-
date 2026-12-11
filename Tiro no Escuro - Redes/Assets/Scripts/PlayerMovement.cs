using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading;
using System.Globalization;

public class PlayerController : MonoBehaviour
{

    //Movimentação
    private Rigidbody2D rb => GetComponent<Rigidbody2D>();
    [SerializeField] private float speed = 5f;
    private Vector2 direction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }


    // Update is called once per frame
    void Update()
    {
        
    }

    public void Move(InputAction.CallbackContext context)
    {
        direction = context.ReadValue<Vector2>();
        rb.linearVelocity = direction.normalized * speed;
    }
}