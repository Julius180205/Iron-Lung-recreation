using UnityEngine;

public class SubmarineButton : MonoBehaviour
{
    public enum ButtonAction
    {
        Forward,
        Backward,
        RotateLeft,
        RotateRight,
        CheckCoordinates
    }

    [SerializeField] private ButtonAction action;
    [SerializeField] private SubmarineController submarine;
    [SerializeField] private CoordinateManager coordinateMission;

    private bool isHeld;

    private void Update()
    {
        if (!isHeld)
            return;

        switch (action)
        {
            case ButtonAction.Forward:
                submarine.MoveForward();
                break;

            case ButtonAction.Backward:
                submarine.MoveBackward();
                break;

            case ButtonAction.RotateLeft:
                submarine.RotateLeft();
                break;

            case ButtonAction.RotateRight:
                submarine.RotateRight();
                break;
        }
    }

    public void Press()
    {
        if (action == ButtonAction.CheckCoordinates)
        {
            coordinateMission.CheckCoordinates();
            return;
        }

        isHeld = true;

        Debug.Log("Button pressed: " + gameObject.name);
    }

    public void Release()
    {
        isHeld = false;

        Debug.Log("Button released: " + gameObject.name);
    }
}