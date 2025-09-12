using UnityEngine;
using System.Collections;
public class Bullet : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed = 800f;

    public Vector2 direction;
    public int damage = 40;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

    }

    public void FixedUpdate()
    {
        rb.linearVelocity = transform.up * speed;
        Destroy(gameObject, 10.0f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Bullet hit " + collision.gameObject.name);
        if (collision.gameObject.CompareTag("Asteroid"))
        {
            Destroy(collision.gameObject);
        }
        // Update is called once per frame
    }
}
