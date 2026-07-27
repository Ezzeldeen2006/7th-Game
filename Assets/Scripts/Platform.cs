using UnityEngine;

public class Platform : MonoBehaviour
{
    private float speed = 2f;
    private bool hasLanded = false;
    private Vector3 raisePodium;
    private float raisePodiumSpeed = 1.2f;
    private int direction = 1;

    // Cached once. This runs every frame and read `transform` up to three times per frame;
    // it is a native property call, not a field.
    private Transform tf;

    private void Awake()
    {
        tf = transform;
    }

    // The empty Start() was removed. Unity calls every message it finds on a MonoBehaviour,
    // so an empty one is a real (if small) per-object cost for nothing -- and more usefully,
    // its absence says the object genuinely has no start-up work.

    // Update is called once per frame
    void Update()
    {
        if (!hasLanded)
            PlatformMovement();
        else
        {
            tf.position = Vector3.MoveTowards(tf.position, raisePodium, raisePodiumSpeed * Time.deltaTime);
        }
    }

    private void PlatformMovement()
    {
        float moveAmount = speed * Time.deltaTime;

        // Read once, modify, write once. `transform.position` returns a copy, so
        // `transform.position += ...` is already a get-then-set -- this just avoids doing the
        // get twice when the bounds are then checked.
        Vector3 position = tf.position;
        position.z += moveAmount * direction;
        tf.position = position;

        if (position.z >= 49f)
        {
            direction = -1;
        }
        else if (position.z <= 38f)
        {
            direction = 1;
        }
    }

    public void AscendPodium()
    {
        hasLanded = true;
        raisePodium = tf.position + new Vector3(0, 5f, 0);
    }
}
