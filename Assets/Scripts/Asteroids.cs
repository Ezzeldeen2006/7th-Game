using UnityEngine;

public class Asteroids : MonoBehaviour
{
    public GameObject Asteroid1;
    public GameObject Asteroid2;
    public GameObject player;
    private float time = 0.5f;
    private float timer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if(timer>= time)
        {
            timer = 0f;
            Vector3 spawnPosition = new Vector3(player.transform.position.x + Random.Range(-10f, 10f),
                player.transform.position.y + 10f,
                player.transform.position.z + Random.Range(-10f, 10f));

            GameObject asteroidPreFab = Random.value <0.5f? Asteroid1 : Asteroid2;
            GameObject spawnedAsteroid= Instantiate(asteroidPreFab,spawnPosition,Quaternion.identity);
            Destroy(spawnedAsteroid, 5f);

           
        }
    }

}


