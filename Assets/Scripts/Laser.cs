using UnityEngine;

public class Laser : MonoBehaviour
{
    private Rigidbody rb;
    private float velocity = 120f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        Physics.IgnoreCollision(GetComponent<Collider>(),GameObject.FindWithTag("Player").GetComponent<Collider>());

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
