using UnityEngine;
using TMPro;
using System.Text;

[System.Serializable]
public class Destination
{
    public float x;
    public float y;
    public bool completed;
}

public class CoordinateManager : MonoBehaviour
{
    [Header("Submarine")]
    [SerializeField] private Transform submarine;

    [Header("Destinations")]
    [SerializeField] private Destination[] destinations = new Destination[5];

    [Header("Settings")]
    [SerializeField] private float tolerance = 1f;

    [Header("Physical Displays")]
    [SerializeField] private TextMeshPro targetText;
    [SerializeField] private TextMeshPro messageText;

    private int currentDestination = 0;

    private void Start()
    {
        UpdateTargetDisplay();
        messageText.text = "";
    }

    public void CheckCoordinates()
    {
        if (currentDestination >= destinations.Length)
            return;

        Destination target = destinations[currentDestination];

        float currentX = submarine.position.x;
        float currentY = submarine.position.z;

        bool correctX = Mathf.Abs(currentX - target.x) <= tolerance;
        bool correctY = Mathf.Abs(currentY - target.y) <= tolerance;

        if (correctX && correctY)
        {
            target.completed = true;
            currentDestination++;

            if (currentDestination >= destinations.Length)
            {
                messageText.text = "ALL SCANS COMPLETED";
            }
            else
            {
                messageText.text = "SCAN SUCCESFUL";
            }

            UpdateTargetDisplay();

            Debug.Log("Destination completed!");
        }
        else
        {
            messageText.text = "ERROR: INCORRECT COORDINATES";

            Debug.Log("Incorrect coordinates!");
        }
    }

    private void UpdateTargetDisplay()
    {
        StringBuilder display = new StringBuilder();

        for (int i = 0; i < destinations.Length; i++)
        {
            Destination destination = destinations[i];

            string line =
                "X: " + destination.x.ToString("F1") +
                "   Y: " + destination.y.ToString("F1");

            if (destination.completed)
            {
                line = "<s>" + line + "</s>";
            }

            display.AppendLine(
                "" + (i + 1) + ": " + line
            );
        }

        targetText.text = display.ToString();
    }
}