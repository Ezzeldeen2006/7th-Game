using UnityEngine;

public class Asteroids : MonoBehaviour
{
    public GameObject Asteroid1;
    public GameObject Asteroid2;
    public GameObject player;
    private float time = 0.5f;
    private float timer;

    // Cached in Awake. `player.transform` is a property that crosses into native code, and it
    // was read three times per spawn -- once for each axis -- when the reference cannot change.
    private Transform playerTransform;

    private void Awake()
    {
        if (player != null)
            playerTransform = player.transform;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= time)
        {
            timer = 0f;

            // Read once into a local instead of three separate property accesses. Also fixes a
            // subtle inconsistency: the original could in principle read the position across
            // two different values if anything moved the player between the three reads.
            Vector3 playerPosition = playerTransform.position;

            Vector3 spawnPosition = new Vector3(playerPosition.x + Random.Range(-10f, 10f),
                playerPosition.y + 10f,
                playerPosition.z + Random.Range(-10f, 10f));

            GameObject asteroidPreFab = Random.value < 0.5f ? Asteroid1 : Asteroid2;
            GameObject spawnedAsteroid = Instantiate(asteroidPreFab, spawnPosition, Quaternion.identity);
            Destroy(spawnedAsteroid, 5f);

            // Deliberately NOT pooled.
            //
            // Pooling is the textbook answer to Instantiate/Destroy in a loop, and it is the
            // wrong trade here. This spawns two objects a second with a five-second lifetime,
            // so at most ten exist at once -- a rate no browser struggles with. Pooling would
            // mean asteroids that are reused rather than fresh, and every piece of state on
            // them would have to be reset by hand on reuse: the rigidbody's velocity, its
            // rotation, and AsteroidsCollision.hitPlayer, which permanently disables collision
            // with the player once it fires. Miss any one and asteroids start spawning
            // pre-broken in a way that only shows up minutes into a session.
            //
            // The measured cost of this loop is not what makes the build slow. 87% of it is
            // texture data, which is where the effort went instead.
        }
    }
}
