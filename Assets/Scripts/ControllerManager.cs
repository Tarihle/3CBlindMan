using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ControllerManager : Singleton<ControllerManager>
{ 
    private Gamepad m_Controller = null;    /* Controller */

    /// <summary>Currently used controller getter/setter.</summary>
    public Gamepad UsedController
    {
        get
        {
            return m_Controller;
        }
    }

    // Start is called before the first frame update
    void Awake()
    {
        /* Fetching and showing controller */
        m_Controller = Gamepad.current;
        if (Gamepad.current == null)
        {
            Debug.Log("Using: Keyboard and Mouse");
        }
        else if (Gamepad.current.name != "DualShock4GamepadHID")
        {
            Debug.Log("Using: " + m_Controller.name);
        }
        else
        {
            m_Controller = DS4Custom.GetController();
            Debug.Log("Using: Dual Shock 4");
        }
    }
}
