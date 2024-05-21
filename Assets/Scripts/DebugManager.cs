using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class DebugManager : Singleton<DebugManager>
{
    //[Header("Skybox Material")]
    //[SerializeField]
    //private Material m_BlackMat;
    //[SerializeField]
    //private Material m_DefaultMat;

    //bool m_IsDefaultMatOn = false;

    private Light m_Sun;

    // Start is called before the first frame update
    void Start()
    {
        //RenderSettings.skybox = m_BlackMat;
        m_Sun = GetComponentInChildren<Light>();
    }

    // Update is called once per frame
    void Update()
    {
        //if (Input.GetKeyDown(KeyCode.F2))
        //{
        //    m_IsDefaultMatOn = !m_IsDefaultMatOn;

        //    if (m_IsDefaultMatOn)
        //        RenderSettings.skybox = m_DefaultMat;
        //    else
        //        RenderSettings.skybox = m_BlackMat;
        //}

        if (Input.GetKeyDown(KeyCode.F2))
        {
            m_Sun.enabled = !m_Sun.enabled;
        }

            if (Input.GetKeyDown(KeyCode.V))
        {
            Gamepad.current.SetMotorSpeeds(0.5f, 0.75f);
        }
    }
}
