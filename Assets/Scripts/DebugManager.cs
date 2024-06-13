using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class DebugManager : Singleton<DebugManager>
{
    private Light m_Sun;    /* Directional Light */

    // Start is called before the first frame update
    void Start()
    {
        m_Sun = GetComponentInChildren<Light>();
    }

    // Update is called once per frame
    void Update()
    {
        /* Toggling sun on/off */
        if (Input.GetKeyDown(KeyCode.F2))
        {
            m_Sun.enabled = !m_Sun.enabled;
        }

        /* Controller Haptic testing */
        if (Input.GetKeyDown(KeyCode.V))
        {
            Gamepad.current.SetMotorSpeeds(0.5f, 0.75f);
        }
    }
}
