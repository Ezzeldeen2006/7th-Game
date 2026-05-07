using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Player : MonoBehaviour
{
    public Camera cam;
    private Rigidbody rb;
    private Vector3 moveVector;
    private float force;
    private bool isMoving;
    private float jumpForce = 8f;
    private bool wantToJump;
    private bool isGrounded;
    public GameObject Laser;
    private bool canPlay=true;
    public GameObject Platform;
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    private void Awake()
    {
         rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (canPlay)
        {
            GetMovementVectorWithCamera();
            isMoving = moveVector.magnitude > 0;

            force = Input.GetKey(KeyCode.LeftShift) ? 10f : 5f;
            if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            {
                wantToJump = true;
            }
            if (Input.GetMouseButtonDown(0))
            {
                ShootLaser();
            }
        }



    }
    private void FixedUpdate()
    {
        isGrounded = IsGroundedWithCorrectSlope();
        PlayerMove();
        SetLinearDamping();

        if(wantToJump)
        {
            Jump();
        }
       
    }
    private bool IsGroundedWithCorrectSlope()
    {
        if(Physics.Raycast(rb.position , Vector3.down, out RaycastHit hit,0.6f))
        {
            if(hit.collider.CompareTag("ground"))
            {
               float angle= Vector3.Angle(hit.normal, Vector3.up);
                return angle < 40f;
            }
            
        }
        return false;
    }
    private void Jump()
    {
        rb.AddForce(Vector3.up * jumpForce,ForceMode.Impulse);
        wantToJump = false;
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("RespawnPlane") || collision.collider.CompareTag("Asteroid"))
        {
            if(canPlay)
           Respawn();
        }
    }

    private void SetLinearDamping()
    {
        rb.linearDamping = isMoving ? 0.5f : 2.0f;
    }
    private void PlayerMove()
    {
        rb.AddForce(moveVector * force);
    }

    private void GetMovementVectorWithCamera()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 camForward = cam.transform.forward;
        Vector3 camRight = cam.transform.right;

        camForward.y = 0;
        camRight.y = 0;


        moveVector = x * camRight + z * camForward;
        moveVector.Normalize();

    }
    private void Respawn()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.position = new Vector3(95f, 2.5f, 23f);
    }
    private void ShootLaser()
    {
        Vector3 laserDirection = cam.transform.forward;
        laserDirection.y = 0;
        laserDirection.Normalize();
        Vector3 spawnPosition = rb.position + laserDirection;

        Quaternion laserRotation = Quaternion.LookRotation(laserDirection);
        Instantiate(Laser, spawnPosition, laserRotation);
    }
    private void OnApplicationFocus(bool focus)
    {
        if (focus)
            Cursor.lockState = CursorLockMode.Locked;
        else
            Cursor.lockState = CursorLockMode.None;
    }

    private void OnTriggerEnter(Collider other)
    {
        
        if(other.gameObject.name.Contains("LandedOnTopOfPodium"))
        {
            GameEnded();

        }
    }
    private void GameEnded()
    {
        canPlay = false;
        rb.isKinematic = true;
        transform.SetParent(Platform.transform);
        ChangePlayerColorToBlue();
        Platform.GetComponent<Platform>().AscendPodium();
    }

    //Ai Assisted, i wanted to know how to acces the AtomBallSpheres since my script is on the AtomBall
    private void ChangePlayerColorToBlue()
    {
        Transform atomBallCore = transform.Find("AtomBallSpheres");
        Renderer r = atomBallCore.GetComponent<Renderer>();
        r.material.color = Color.blue;
        Light pointLight = GetComponentInChildren<Light>();
        pointLight.color = Color.blue;

    }

}

