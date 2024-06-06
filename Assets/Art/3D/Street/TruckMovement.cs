using UnityEngine;

public class TruckMovement : MonoBehaviour
{
    public Transform startPoint;
    public Transform endPoint;
    public float truckSpeed = 1f;
    public float delayStartTruck;
    private bool startMoving = false;
    private float respawnThreshold = 1f;

    void Start()
    {
        transform.position = startPoint.position;
        Invoke(nameof(StartMovement), delayStartTruck);
    }

    void FixedUpdate()
    {
        if (!startMoving)
            return;

        Move();
    }

    private void Move()
    {
        Vector3 direction = (endPoint.position - startPoint.position).normalized;
        transform.position += direction * Time.fixedDeltaTime * truckSpeed;

        // Check if the truck has reached the end point
        if (Vector3.Distance(transform.position, endPoint.position) < respawnThreshold)
        {
            // Respawn the truck back at the start point
            transform.position = startPoint.position;
        }
    }

    private void StartMovement()
    {
        startMoving = true;
    }
}