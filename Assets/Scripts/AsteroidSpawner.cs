using UnityEngine;
using System.Collections;

public class AsteroidSp : MonoBehaviour
{
    public Vector2 spawnStart = new Vector2(-8f, 5f);
    public float spawnRate = 1f;
    public float currentAsteroid = 0f;
    private float maxSpawn = 20f;

    public GameObject[] prefabs;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        IEnumerator method = SpawnAsteroids();
        StartCoroutine(method);
        
    }

    // Update is called once per frame
    IEnumerator SpawnAsteroids()
    {
        while (currentAsteroid < maxSpawn)
        {
            Vector2 spawnPostion = new Vector2(-6, Random.Range(-spawnStart.y, spawnStart.y));
            GameObject asteroid = prefabs[Random.Range(0, prefabs.Length)];
            Instantiate(asteroid, spawnPostion, Quaternion.identity);
            currentAsteroid += 1;
            yield return new WaitForSeconds(maxSpawn / (maxSpawn - currentAsteroid) * spawnRate);
        }
    }
    
}
