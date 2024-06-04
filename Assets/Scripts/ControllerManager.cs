using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ControllerManager : Singleton<ControllerManager>
{ 
    private Gamepad m_Controller = null;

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

        //if (m_Controller == null)
        //    Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
