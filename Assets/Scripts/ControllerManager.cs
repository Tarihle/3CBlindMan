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
            Debug.Log(m_Controller.added);
            return m_Controller;
        }
    }

    // Start is called before the first frame update
    void Awake()
    {
        m_Controller = Gamepad.current;
        if (Gamepad.current.name != "DualShock4GamepadHID")
        {
            Debug.Log("Using: " + m_Controller.name);
        }
        else if (Gamepad.current == null)
        {
            Debug.Log("Using: Keyboard and Mouse");
        }
        else
        {
            m_Controller = DS4Custom.GetController();
            Debug.Log("Using: Dual Shock 4");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
