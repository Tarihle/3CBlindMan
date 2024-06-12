using UnityEngine;

public class AdvancedSound : MonoBehaviour
{
    [SerializeField] private AudioClip soundClip;  // The sound clip to be played
    [SerializeField] private Transform playerTransform;  // Reference to the player's transform
    [Range(0.0f, 1.0f)] [SerializeField] private float originalVolume = 1.0f;  // Original volume controlled by slider

    private AudioSource audioSource;

    void Start()
    {
        // Initialize the AudioSource component
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = soundClip;
        audioSource.loop = true;
        audioSource.spatialBlend = 1.0f; // Set to 3D sound
        audioSource.playOnAwake = false;

        // Start playing the sound
        audioSource.Play();
    }

    void Update()
    {
        if (playerTransform != null)
        {
            // Calculate the distance between the player and the sound source
            float distance = Vector3.Distance(transform.position, playerTransform.position);

            // Adjust volume based on the inverse square law
            float distanceVolume = originalVolume / (distance * distance);

            // Calculate the angle between the player's forward direction and the direction to the sound source
            Vector3 directionToPlayer = playerTransform.position - transform.position;
            float angle = Vector3.Angle(playerTransform.forward, directionToPlayer);

            // Adjust volume based on the angle (facing direction)
            float directionalVolume = Mathf.Clamp01(1.0f - (angle / 180.0f));

            // Combine distance-based and directional volume adjustments
            audioSource.volume = distanceVolume * directionalVolume;
        }
    }
}
