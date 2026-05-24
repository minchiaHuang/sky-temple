using UnityEngine;

// This script moves the player smoothly toward a target position.
public class PlayerMover : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Vector3 targetPosition;
    private bool isMoving = false;

    void Start()
    {
        // Set the initial target to current position to avoid moving at start.
        targetPosition = transform.position;
    }

    void Update()
    {
        if (isMoving)
        {
            // Move the player toward the target position every frame.
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

            // Stop moving once we are close enough to the target.
            if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
            {
                transform.position = targetPosition;
                isMoving = false;
            }
        }
    }

    // Call this function from other scripts to make the player move.
    public void MoveTo(Vector3 newPosition)
    {
        // We move to the new position but keep our current Y height (to stay on top of platforms).
        targetPosition = new Vector3(newPosition.x, transform.position.y, newPosition.z);
        isMoving = true;
    }
}
