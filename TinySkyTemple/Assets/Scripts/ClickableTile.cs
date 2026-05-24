using UnityEngine;

// This script detects when the player clicks on this platform and tells the player to move here.
public class ClickableTile : MonoBehaviour
{
    private PlayerMover player;

    [Header("Audio")]
    // TODO: Assign a soft click sound clip here
    public AudioSource clickAudioSource;

    void Start()
    {
        // Find the Player in the scene by looking for the PlayerMover script.
        player = Object.FindAnyObjectByType<PlayerMover>();
    }

    // OnMouseDown is called when the user clicks the object (needs a Collider).
    void OnMouseDown()
    {
        if (player != null)
        {
            // Tell the player to move to this platform's position.
            player.MoveTo(transform.position);

            // Play click sound
            if (clickAudioSource != null && clickAudioSource.clip != null)
            {
                clickAudioSource.Play();
            }
        }
    }
}
