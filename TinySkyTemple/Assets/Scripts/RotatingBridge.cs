using UnityEngine;

// This script rotates the bridge by 90 degrees every time it is clicked.
public class RotatingBridge : MonoBehaviour
{
    public float rotationSpeed = 200f;
    private Quaternion targetRotation;
    private bool isRotating = false;

    [Header("Audio")]
    // TODO: Assign a gentle chime sound clip here
    public AudioSource rotateAudioSource;

    void Start()
    {
        // Start with the current rotation.
        targetRotation = transform.rotation;
    }

    void Update()
    {
        if (isRotating)
        {
            // Smoothly rotate toward the target orientation.
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            // Stop rotating once we are almost at the target.
            if (Quaternion.Angle(transform.rotation, targetRotation) < 0.1f)
            {
                transform.rotation = targetRotation;
                isRotating = false;
            }
        }
    }

    void OnMouseDown()
    {
        // If it's already rotating, don't start a new rotation.
        if (isRotating) return;

        // Add 90 degrees to the current target rotation on the Y axis.
        targetRotation *= Quaternion.Euler(0, 90, 0);
        isRotating = true;

        // Play rotation sound
        if (rotateAudioSource != null && rotateAudioSource.clip != null)
        {
            rotateAudioSource.Play();
        }
    }
}
