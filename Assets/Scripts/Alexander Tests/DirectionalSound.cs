using UnityEngine;

public class DirectionalSound : MonoBehaviour
{
    [SerializeField] private AudioClip soundClip;
    [SerializeField] private Transform playerTransform;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = soundClip;
        audioSource.loop = true;
        audioSource.spatialBlend = 1.0f; // Set to 3D sound
        audioSource.playOnAwake = false;

        audioSource.Play();
    }

    void Update()
    {
        if (playerTransform != null)
        {
            Vector3 directionToPlayer = playerTransform.position - transform.position;
            float angle = Vector3.Angle(playerTransform.forward, directionToPlayer);

            // Adjust volume based on the angle
            audioSource.volume = Mathf.Clamp01(1.0f - (angle / 180.0f));
        }
    }
}