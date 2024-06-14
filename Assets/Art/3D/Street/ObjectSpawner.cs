using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    public GameObject prefabToSpawn; // The prefab to be spawned
    public Transform[] spawnPoints; // Array of empty objects serving as spawn points

    // Method to spawn objects at each spawn point
    public void SpawnObjects()
    {
        foreach (Transform spawnPoint in spawnPoints)
        {
            Instantiate(prefabToSpawn, spawnPoint.position, spawnPoint.rotation);
        }
    }
}