using UnityEngine;

public class Platform : MonoBehaviour
{
    private float speed = 2f;
    private bool hasLanded = false;
    private Vector3 raisePodium;
    private float raisePodiumSpeed = 1.2f;
    private int direction = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      
    }
    // Update is called once per frame
    void Update()
    {
        if (!hasLanded)
            PlatformMovement();
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, raisePodium, raisePodiumSpeed * Time.deltaTime);
        }


    }

    private void PlatformMovement()
    {
        float moveAmount = speed * Time.deltaTime;
        transform.position += new Vector3(0, 0, moveAmount * direction);

        if (transform.position.z >= 49f)
        {
            direction = -1;
        }
        else if (transform.position.z <= 38f)
        {
            direction = 1;
        }



    }
    public void AscendPodium()
    {
        hasLanded = true;
        raisePodium = transform.position + new Vector3(0, 5f, 0);
    }
}
