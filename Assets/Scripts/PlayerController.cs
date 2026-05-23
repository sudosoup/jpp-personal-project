using UnityEngine;

public class PlayerController : MonoBehaviour
{

    private float speed = 5.0f;
    private float lateralSpeed = 8.0f;
    private float rotateSpeed = 10.0f;
    private float resetSpeed = 10.0f;
    private float maxRollOffset = 20.0f;
    private float neutralXAngle = -90.0f;
    private float currentXAngle;
    private float fixedYAngle;
    private float fixedZAngle;
    private Rigidbody playerRb;
    private float horizontalInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        currentXAngle = neutralXAngle;
        // capture Y and Z once at start and never read them from the transform again
        fixedYAngle = transform.eulerAngles.y;
        fixedZAngle = transform.eulerAngles.z;
    }

    // Update is called once per frame
    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");

        MovePlayer();

        ConstrainMovement();



    }
    void MovePlayer(){
        
        // move player forward
        playerRb.AddForce(Vector3.forward * speed * Time.deltaTime, ForceMode.Impulse);

        // move player based on horizontal input
        Vector3 velocity = playerRb.linearVelocity;
        velocity.x = horizontalInput * lateralSpeed;
        playerRb.linearVelocity = velocity;

    }

    void ConstrainMovement()
    {
            // target is neutral when no input, or offset in input direction
            float targetX = neutralXAngle - (maxRollOffset * horizontalInput);
            float lerpSpeed = horizontalInput != 0 ? rotateSpeed : resetSpeed;

            currentXAngle = Mathf.Lerp(currentXAngle, targetX, lerpSpeed * Time.deltaTime);

            // write all axes from stored values — never read back from transform
            transform.rotation = Quaternion.Euler(currentXAngle, fixedYAngle, fixedZAngle);

            // wrap player position at track boundaries
            Vector3 pos = transform.position;
            if (pos.x > 150f)
                pos.x = -150f;
            else if (pos.x < -150f)
                pos.x = 150f;
            transform.position = pos;
    }
}
