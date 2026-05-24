using UnityEngine;
using UnityEngine.UI;

// This script detects when the player enters the exit zone and shows a message.
public class ExitTrigger : MonoBehaviour
{
    [Header("Settings")]
    public float pulseSpeed = 2f;
    public float pulseAmount = 0.1f;
    public Color pulseColor = new Color(1f, 0.9f, 0.7f, 1f);

    [Header("References")]
    public ParticleSystem successParticles;
    public GameObject levelCompleteUI;
    // TODO: Assign a soft completion sound clip here
    public AudioSource completionAudioSource;

    private bool levelComplete = false;
    private Vector3 initialScale;
    private Material mat;
    private Color initialEmissionColor;

    void Start()
    {
        initialScale = transform.localScale;
        var renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            mat = renderer.material;
            if (mat.HasProperty("_EmissionColor"))
            {
                initialEmissionColor = mat.GetColor("_EmissionColor");
            }
        }

        if (levelCompleteUI != null)
        {
            levelCompleteUI.SetActive(false);
        }
    }

    void Update()
    {
        if (!levelComplete)
        {
            // Gentle scale pulse
            float pulse = Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
            transform.localScale = initialScale * (1f + pulse);

            // Gentle emission pulse
            if (mat != null && mat.HasProperty("_EmissionColor"))
            {
                float emissionPulse = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;
                mat.SetColor("_EmissionColor", initialEmissionColor * (1f + emissionPulse * 0.5f));
            }
        }
    }

    // This is called when another object with a Rigidbody and Collider enters the trigger.
    void OnTriggerEnter(Collider other)
    {
        // Check if the object entering the trigger is the player.
        if (other.GetComponent<PlayerMover>() != null && !levelComplete)
        {
            levelComplete = true;
            Debug.Log("<color=gold><b>Level Complete! Tiny Sky Temple Conquered!</b></color>");
            
            // Visual feedback: simple scale up effect.
            transform.localScale = initialScale * 1.5f;

            if (successParticles != null)
            {
                successParticles.Play();
            }

            if (levelCompleteUI != null)
            {
                levelCompleteUI.SetActive(true);
            }

            // Play completion sound
            if (completionAudioSource != null && completionAudioSource.clip != null)
            {
                completionAudioSource.Play();
            }
        }
    }
}
