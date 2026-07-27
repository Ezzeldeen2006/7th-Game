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
    private bool canPlay = true;
    public GameObject Platform;

    // Cached in Awake instead of being fetched every frame.
    //
    // `transform` and `cam.transform` look like plain fields but are properties that cross
    // into native code on every access. GetMovementVectorWithCamera reads cam.transform twice
    // per frame, and the reference cannot change -- the camera is assigned in the inspector
    // and never swapped.
    private Transform camTransform;
    private Platform platformScript;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (cam != null)
            camTransform = cam.transform;

        // Resolved once here rather than inside GameEnded. GetComponent is a per-call type
        // search, and doing it at the moment the player wins means paying for it during the
        // one frame that is already spawning the ending sequence.
        if (Platform != null)
            platformScript = Platform.GetComponent<Platform>();
    }

    // Update is called once per frame
    void Update()
    {
        if (canPlay)
        {
            GetMovementVectorWithCamera();

            // sqrMagnitude, not magnitude. magnitude computes a square root purely to compare
            // against zero, and the comparison is identical either way: a vector is non-zero
            // exactly when its squared length is non-zero. Same result, no sqrt, every frame.
            isMoving = moveVector.sqrMagnitude > 0f;

            force = Input.GetKey(KeyCode.LeftShift) ? 10f : 5f;
            if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            {
                wantToJump = true;
            }
            if (Input.GetMouseButtonDown(0))
            {
                // Lock the cursor HERE, on a click, because a click is a user gesture.
                // See OnApplicationFocus below for why that distinction destroyed the web build.
                if (Cursor.lockState != CursorLockMode.Locked)
                {
                    Cursor.lockState = CursorLockMode.Locked;
                }
                ShootLaser();
            }
        }
    }

    private void FixedUpdate()
    {
        isGrounded = IsGroundedWithCorrectSlope();
        PlayerMove();
        SetLinearDamping();

        if (wantToJump)
        {
            Jump();
        }
    }

    private bool IsGroundedWithCorrectSlope()
    {
        if (Physics.Raycast(rb.position, Vector3.down, out RaycastHit hit, 0.6f))
        {
            if (hit.collider.CompareTag("ground"))
            {
                float angle = Vector3.Angle(hit.normal, Vector3.up);
                return angle < 40f;
            }
        }
        return false;
    }

    private void Jump()
    {
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        wantToJump = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("RespawnPlane") || collision.collider.CompareTag("Asteroid"))
        {
            if (canPlay)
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

        Vector3 camForward = camTransform.forward;
        Vector3 camRight = camTransform.right;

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
        Vector3 laserDirection = camTransform.forward;
        laserDirection.y = 0;
        laserDirection.Normalize();
        Vector3 spawnPosition = rb.position + laserDirection;

        Quaternion laserRotation = Quaternion.LookRotation(laserDirection);
        Instantiate(Laser, spawnPosition, laserRotation);
    }

    /*
     * Releases the cursor on focus loss. It no longer GRABS it on focus gain, and that one
     * line was the entire reason the WebGL build showed a blank screen.
     *
     * The chain: the page loads, Unity raises OnApplicationFocus(true), this asked the browser
     * for pointer lock -- and every browser refuses pointer lock that was not triggered by a
     * user gesture, rejecting with "NotAllowedError: A user gesture is required to request
     * Pointer Lock." Unity's WebGL runtime treats that rejected promise as a fatal error,
     * invokes its abort handler, and calls loseContext() on the WebGL context. A lost context
     * draws nothing, ever again.
     *
     * So the game loaded perfectly, reported no error on the page, and rendered black. The
     * only trace was one console line about pointer lock, which reads like a warning rather
     * than the cause of death.
     *
     * Locking now happens on the first click (see Update), which is a genuine user gesture and
     * is what every browser-based game does. Releasing on focus loss needs no gesture and
     * stays here, so alt-tabbing still frees the mouse.
     *
     * This is not WebGL-only defensive code -- lock-on-click is also better on desktop, where
     * the old behaviour stole the cursor the instant the window was focused.
     */
    private void OnApplicationFocus(bool focus)
    {
        if (!focus)
        {
            Cursor.lockState = CursorLockMode.None;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name.Contains("LandedOnTopOfPodium"))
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
        platformScript.AscendPodium();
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
