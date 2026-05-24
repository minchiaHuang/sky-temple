using UnityEngine;

// A staircase section that rotates 90 degrees per tap around its own pivot.
// When its Y rotation reaches connectedYAngle (within tolerance), it opens the
// dynamic edge between edgeA and edgeB so the path connects.
public class RotatingSection : MonoBehaviour
{
    public float rotationSpeed = 120f;

    [Tooltip("Y euler angle (degrees) at which the path connects.")]
    public float connectedYAngle = 0f;

    [Tooltip("Tolerance in degrees for considering it connected.")]
    public float angleTolerance = 5f;

    [Header("Dynamic edge to toggle (e.g. W_rotTop and W_exit)")]
    public Waypoint edgeA;
    public Waypoint edgeB;

    private Quaternion targetRotation;
    private bool isRotating;

    void Start()
    {
        targetRotation = transform.rotation;
        UpdateEdge();
    }

    void Update()
    {
        if (!isRotating) return;

        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

        if (Quaternion.Angle(transform.rotation, targetRotation) < 0.1f)
        {
            transform.rotation = targetRotation;
            isRotating = false;
            UpdateEdge();
        }
    }

    // Called by TapInputHandler when the section is tapped.
    public void Rotate()
    {
        if (isRotating) return;
        targetRotation *= Quaternion.Euler(0, 90f, 0);
        isRotating = true;
        SetEdge(false); // disconnect mid-rotation so you can't cross while it moves
    }

    private void UpdateEdge()
    {
        float y = transform.eulerAngles.y;
        float delta = Mathf.Abs(Mathf.DeltaAngle(y, connectedYAngle));
        SetEdge(delta <= angleTolerance);
    }

    private void SetEdge(bool connected)
    {
        if (edgeA == null || edgeB == null) return;
        edgeA.SetDynamicNeighbor(edgeB, connected);
        edgeB.SetDynamicNeighbor(edgeA, connected);
    }
}
