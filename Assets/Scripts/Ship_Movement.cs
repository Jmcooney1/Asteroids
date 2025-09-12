using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class Ship_Movement : MonoBehaviour
{

    private Rigidbody2D rb;
    private bool isAlive = true;
    public float shipRotationSpeed = 100f;
    public float shipThrust = 30f;

    public float bulletSpeed = 20f;

    public bool isThrusting = false;
    public bool isShooting = false;

    public GameObject bulletPrefab;
    private Vector2 startPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = new Vector2(0f,-3.41f);
    }

    // Update is called once per frame
    void OnRotate(InputValue value)
    {
        Debug.Log("Rotate" + value);
        float rotationInput = value.Get<float>();
        if (isAlive && rotationInput != 0)
        {
            rb.AddTorque(-rotationInput * shipRotationSpeed * Time.deltaTime);
        }

    }

    void OnThrust(InputValue value)
    {
        Debug.Log("Thrust" + value);
        isThrusting = value.isPressed;
    }


    void FixedUpdate()
    {
        if (isAlive && isThrusting)
        {
            rb.AddForce(transform.up * shipThrust);
            rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, shipThrust);
            isThrusting = false;
        }

        if (isAlive && isShooting)
        {
            isShooting = false;
        }

    }

    private void OnShoot(InputValue value)
    {
        GameObject bullet = Instantiate(bulletPrefab, transform.position + transform.up * 1.0f, transform.rotation);
        Debug.Log("Shoot");
        if (value.isPressed)
        {
            isShooting = true;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Ship hit " + collision.gameObject.name);
        if (collision.gameObject.CompareTag("Asteroid"))
        {
            isAlive = false;
            Debug.Log("Ship Destroyed");
            Resqwan();
        }
    }

    void Resqwan()
    {
        isAlive = true;
        transform.position = startPosition;
        rb.linearVelocity = Vector2.zero;
    }
}