using UnityEngine;

public class DistanceBasedSound : MonoBehaviour
{
    [SerializeField] private AudioClip soundClip;  // The sound clip to be played
    [SerializeField] private Transform playerTransform;  // Reference to the player's transform
    private AudioSource audioSource;

    private float originalVolume;

    void Start()
    {
        // Initialize the AudioSource component
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = soundClip;
        audioSource.loop = true;
        audioSource.playOnAwake = false;

        // Store the original volume
        originalVolume = audioSource.volume;

        // Start playing the sound
        audioSource.Play();
    }

    void Update()
    {
        if (playerTransform != null)
        {
            // Calculate the distance between the player and the sound source
            float distance = Vector3.Distance(transform.position, playerTransform.position);

            // Update the volume based on the inverse square law
            audioSource.volume = originalVolume / (distance * distance);
        }
    }
}