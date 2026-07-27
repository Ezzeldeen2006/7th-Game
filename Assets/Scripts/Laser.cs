using UnityEngine;

public class Laser : MonoBehaviour
{
    private Rigidbody rb;
    private Collider ownCollider;
    private float velocity = 120f;

    // The player's collider, looked up ONCE per session instead of once per shot.
    //
    // GameObject.FindWithTag searches the scene on every call, and this ran in Start on every
    // single laser -- so the cost scaled with how fast you click. It is the only per-shot
    // scene query in the game, and the answer never changes: there is one player, and it
    // outlives every laser.
    //
    // static so the lookup is shared by every laser ever fired. Unity resets statics on domain
    // reload, and the null check below covers entering play mode with domain reload disabled.
    private static Collider playerCollider;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        ownCollider = GetComponent<Collider>();
    }

    void Start()
    {
        if (playerCollider == null)
        {
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
                playerCollider = player.GetComponent<Collider>();
        }

        // Guarded rather than assumed. The original chained
        // FindWithTag("Player").GetComponent<Collider>() and would throw a
        // NullReferenceException if the player did not exist for one frame -- which is
        // reachable: fire, then fall onto the respawn plane in the same frame.
        if (playerCollider != null)
            Physics.IgnoreCollision(ownCollider, playerCollider);

        rb.linearVelocity = transform.forward * velocity;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Asteroid"))
        {
            Destroy(collision.gameObject);
        }
        Destroy(gameObject);
    }
}
