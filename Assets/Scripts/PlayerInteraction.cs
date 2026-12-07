using UnityEngine;
public class PlayerInteraction : MonoBehaviour
{
    public Camera cam;

    [SerializeField] private float interactionDistance = 3f;

    private SubmarineButton currentButton;

    public void StartInteraction()
    {
        Ray ray = cam.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            SubmarineButton button =
                hit.collider.GetComponent<SubmarineButton>();

            if (button != null)
            {
                currentButton = button;
                currentButton.Press();
            }
        }
    }

    public void StopInteraction()
    {
        if (currentButton != null)
        {
            currentButton.Release();
            currentButton = null;
        }
    }
}