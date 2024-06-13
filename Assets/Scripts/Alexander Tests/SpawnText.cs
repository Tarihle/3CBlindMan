using UnityEngine;
using UnityEngine.VFX;

public class SpawnText : MonoBehaviour
{
    public VisualEffect vfx;
    public Transform player;
    public float distance = 10.0f;

    private void Update()
    {
        // Calculate the distance between the player and the VFX object
        float currentDistance = Vector3.Distance(transform.position, player.position);

        // Set the 'drag' parameter based on the distance
        if (currentDistance <= distance)
        {
            //vfx.SetFloat("Drag", 1.0f);
            //vfx.SetFloat("Octaves", 8.0f);
            vfx.SetFloat("Opacity", 0.03f);
            //Debug.Log("In");
        }
        else
        {
            //vfx.SetFloat("Drag", 10.0f);
            //vfx.SetFloat("Octaves", 1.0f);
            vfx.SetFloat("Opacity", 0.00f);
            //Debug.Log("Out");
        }
    }
}