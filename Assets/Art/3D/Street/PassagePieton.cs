using UnityEngine;

public class PassagePieton : MonoBehaviour
{
    public float despawnDelay = 5f; // The duration after which objects will be despawned
    public float despawnTimer = -1f; // Start with -1 to indicate that the timer is not active
    public AudioSource carIdleAudio; // Reference to the CarIdle audio source
    public AudioSource trafficSoundAudio; // Reference to the TrafficSound audio source
    public ObjectSpawner[] objectSpawners; // Array of ObjectSpawner scripts

    void Start()
    {
        // Ensure the AudioSource components are assigned in the inspector
        if (carIdleAudio == null)
        {
            Debug.LogError("CarIdle audio source is not assigned.");
        }

        if (trafficSoundAudio == null)
        {
            Debug.LogError("TrafficSound audio source is not assigned.");
        }

        // Ensure the ObjectSpawner scripts are assigned in the inspector
        if (objectSpawners.Length == 0)
        {
            Debug.LogError("No ObjectSpawners assigned.");
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Player entered trigger, start despawn timer
            despawnTimer = 0f;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Player exited trigger, stop despawn timer
            despawnTimer = -1f;
        }
    }

    void Update()
    {
        if (despawnTimer >= 0f)
        {
            // Despawn timer is active
            despawnTimer += Time.deltaTime;

            if (despawnTimer >= despawnDelay)
            {
                // Despawn timer reached, despawn objects
                DespawnObjectsWithTag("MovingCar");

                // Play the car idle audio
                if (carIdleAudio != null)
                {
                    carIdleAudio.Play();
                }

                // Stop the traffic sound audio
                if (trafficSoundAudio != null)
                {
                    trafficSoundAudio.Stop();
                }

                // Spawn new objects from each ObjectSpawner
                foreach (ObjectSpawner spawner in objectSpawners)
                {
                    if (spawner != null)
                    {
                        spawner.SpawnObjects();
                    }
                }

                despawnTimer = -1f; // Reset timer
            }
        }
    }

    void DespawnObjectsWithTag(string tag)
    {
        GameObject[] objectsWithTag = GameObject.FindGameObjectsWithTag(tag);

        foreach (GameObject obj in objectsWithTag)
        {
            Destroy(obj);
        }
    }
}