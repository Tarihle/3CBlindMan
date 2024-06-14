using UnityEngine;
using UnityEngine.VFX;

public class TitleText : MonoBehaviour
{
    public VisualEffect vfx;
    public Transform player;
    public float secondsToFade = 3.0f;  // Time in seconds after which opacity goes to 0

    private float timer = 0.0f;
    private bool hasFaded = false;

    private void Update()
    {
        timer += Time.deltaTime;

        if (!hasFaded && timer >= secondsToFade)
        {
            vfx.SetFloat("Opacity", 0.00f);
            //vfx.SetFloat("Drag", 3.0f);
            vfx.SetFloat("Octaves", 1.0f);
            hasFaded = true;
        }
    }
}
