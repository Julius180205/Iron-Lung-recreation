using UnityEngine;

public class PlayerMotor : MonoBehaviour
{
    private CharacterController controller;
    private bool isGrounded;
    private Vector3 playerVelocity;

    private Vector3 platformRotationMovement;
    private Transform submarine;
    private float previousRotation;

    public float speed = 5f;
    public float gravity = -9.8f;

    private Vector3 platformMovement;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<CharacterController>();

    }

    // Update is called once per frame
    void Update()
    {
        isGrounded = controller.isGrounded;

        if (platformMovement != Vector3.zero)
        {
            controller.Move(platformMovement);
            platformMovement = Vector3.zero;
        }
    }
    
    // Receive the inputs for our InputManager script and apply them to our character controller
    public void ProcessMove(Vector2 input)
    {
        Vector3 moveDirection = Vector3.zero;

        moveDirection.x = input.x;
        moveDirection.z = input.y;

        controller.Move(
            transform.TransformDirection(moveDirection) *
            speed * Time.deltaTime);
        
        playerVelocity.y += gravity * Time.deltaTime;
        
        if (isGrounded && playerVelocity.y < 0)
        {
            playerVelocity.y = -2f;
        }
        controller.Move(playerVelocity * Time.deltaTime);


    }
    public void ApplyPlatformMovement(Vector3 movement)
    {
        platformMovement += movement;
    }
    public void SetSubmarine(Transform submarineTransform)
    {
        submarine = submarineTransform;
        previousRotation = submarine.eulerAngles.y;
    }

    public void ApplyPlatformRotation()
    {
        if (submarine == null)
            return;

        float currentRotation = submarine.eulerAngles.y;

        float rotationDifference = Mathf.DeltaAngle(
            previousRotation,
            currentRotation
        );

        transform.RotateAround(
            submarine.position,
            Vector3.up,
            rotationDifference
        );

        previousRotation = currentRotation;
    }

    public void PrepareForSubmarineRotation()
    {
        controller.enabled = false;
    }

    public void FinishSubmarineRotation()
    {
        controller.enabled = true;
    }

}
