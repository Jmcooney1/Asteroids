using UnityEngine;
//using Aspqwn = Asteroids_game.Assets.Scripts.AsteroidSpawner.cs;


public class Asteroid_Movement : MonoBehaviour
{

    public float currentAsteroid;
    private Rigidbody2D rb;
    private float scale;
    private float speed = 200f;
    private GameObject spawner;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.AddForce(new Vector2(Random.Range(0, speed), Random.Range(-speed, speed)));
        scale = Random.Range(0.5f, 1.5f);
        transform.localScale = new Vector3(scale, scale, 1);
        spawner = GameObject.Find("Main Camera");
    }

    // Update is called once per frame
    void FixedUpdate()
    {
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Asteroid hit " + collision.gameObject.name);
        if (collision.gameObject.CompareTag("Bullet"))
        {
            Debug.Log("Bullet hit " + collision.gameObject.name);
            Destroy(gameObject);
            currentAsteroid -= 1;
        }
        
        if(collision.gameObject.CompareTag("Ship"))
        {
            Debug.Log("Ship hit " + collision.gameObject.name);
            Destroy(gameObject);
            
        }
    }
}
