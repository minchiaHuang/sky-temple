using UnityEngine;
using UnityEngine.InputSystem;

// Single tap dispatcher. Reads the unified pointer (mouse OR touch via the New
// Input System), raycasts from the camera, and either rotates a tapped section
// or moves the player to a tapped waypoint.
public class TapInputHandler : MonoBehaviour
{
    public Camera cam;
    public PathfindingMover player;

    void Awake()
    {
        if (cam == null) cam = Camera.main;
    }

    void Update()
    {
        var pointer = Pointer.current;
        if (pointer == null) return;
        if (!pointer.press.wasPressedThisFrame) return;

        Vector2 screenPos = pointer.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(screenPos);

        if (!Physics.Raycast(ray, out RaycastHit hit, 1000f)) return;

        var section = hit.collider.GetComponentInParent<RotatingSection>();
        if (section != null)
        {
            section.Rotate();
            return;
        }

        var clickable = hit.collider.GetComponent<WaypointClickable>();
        if (clickable != null && clickable.waypoint != null && player != null)
        {
            player.MoveTo(clickable.waypoint);
        }
    }
}
