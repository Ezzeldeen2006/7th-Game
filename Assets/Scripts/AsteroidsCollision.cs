using UnityEngine;

public class AsteroidsCollision : MonoBehaviour
{
    private bool hitPlayer =false;
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.collider.CompareTag("Player") && !hitPlayer)
        {
            //Assisted by Ai , i wanted to know how to disable the collider without making the asteroid fall from the terrain 
            hitPlayer = true;
            Physics.IgnoreCollision(GetComponent<Collider>(), collision.collider);

            
        }
    }
}
