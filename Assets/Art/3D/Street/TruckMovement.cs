using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TruckMovement : MonoBehaviour
{
    public Transform startPoint, endPoint;
    public float truckSpeed = 1f;
    public float delayStartTruck;
    private bool startMoving = false;
    private float respawnThreshold = 0.1f;

    // Start is called before the first frame update
    void Start()
    {
        transform.position = startPoint.position;

        Invoke(nameof(StartMovement), delayStartTruck);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (!startMoving) return;

        Move();
        Rotate();
    }

    private void Move()
    {
        if (Vector3.Distance(transform.position, endPoint.position) < respawnThreshold) transform.position = startPoint.position;

        Vector3 direction = endPoint.position - transform.position;

        direction = direction.normalized * truckSpeed * Time.fixedDeltaTime;

        transform.position = direction;

    }

    private void Rotate()
    {
        transform.LookAt(endPoint);
    }

    private void StartMovement()
    {
        startMoving = true;
    }
}
