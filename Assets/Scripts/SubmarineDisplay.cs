using UnityEngine;
using TMPro;

public class SubmarineDisplay : MonoBehaviour
{
    [Header("Submarine")]
    [SerializeField] private Transform submarine;

    [Header("Display Text")]
    [SerializeField] private TextMeshPro xText;
    [SerializeField] private TextMeshPro yText;
    [SerializeField] private TextMeshPro directionText;

    private void Update()
    {
        float x = submarine.position.x;
        float y = submarine.position.z;

        xText.text = "X: " + x.ToString("F1");
        yText.text = "Y: " + y.ToString("F1");

        float angle = submarine.eulerAngles.y;
        directionText.text = "" + angle.ToString("F0") + "°";
    }
}
