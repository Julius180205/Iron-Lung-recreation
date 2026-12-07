using UnityEngine;

public class SubmarineController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float rotationSpeed = 30f;

    [SerializeField] private PlayerMotor player;

    private void Start()
    {
        if (player != null)
        {
            player.SetSubmarine(transform);
        }
    }
    
    public void MoveForward()
    {
        Vector3 movement = transform.forward * moveSpeed * Time.deltaTime;

        transform.position += movement;

        if (player != null)
        {
            player.ApplyPlatformMovement(movement);
        }
    }

    public void MoveBackward()
    {
        Vector3 movement = -transform.forward * moveSpeed * Time.deltaTime;

        transform.position += movement;

        if (player != null)
        {
            player.ApplyPlatformMovement(movement);
        }
    }

    public void RotateLeft()
    {
        if (player != null)
            player.PrepareForSubmarineRotation();

        transform.Rotate(
            Vector3.up * -rotationSpeed * Time.deltaTime
        );

        if (player != null)
            player.FinishSubmarineRotation();

    }

    public void RotateRight()
    {
        if (player != null)
            player.PrepareForSubmarineRotation();

        transform.Rotate(
            Vector3.up * rotationSpeed * Time.deltaTime
        );

        if (player != null)
            player.FinishSubmarineRotation();
    }

}