using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.InputSystem;

public class CameraController : Singleton<CameraController>
{
    [SerializeField]
    GameObject m_Player;

    [SerializeField]
    [Range(1f, 5f)]
    float m_Sensitivity = 1f;

    /* Rotation angles in degrees */
    float m_Yaw = 0f;
    float m_Pitch = 0f;

    public float GetYaw()
    {
        return m_Yaw;
    }

    UnityEngine.Vector3 m_OldMousePos;
    UnityEngine.Vector3 m_MousePos;

    private Cane m_Cane;

    //string m_Controller = "";
    private Gamepad m_Controller;

    //Gyroscope m_Gyroscope;

    // Start is called before the first frame update
    void Start()
    {
        /* Initializes the mouse position to an unreachable value */
        m_OldMousePos = new UnityEngine.Vector3(Mathf.Infinity, Mathf.Infinity, 0f);
        m_Cane = FindObjectOfType<Cane>();
        m_Controller = Singleton<ControllerManager>.Instance.UsedController;

        //if (Input.GetJoystickNames().Length != 0)
        //    m_Controller = Input.GetJoystickNames()[0];

        //Debug.Log(Input.GetJoystickNames()[0].Length);


        //for (int i = 0; i < Input.GetJoystickNames().Length; i++)
        //{
        //    Debug.Log(Input.GetJoystickNames()[i].Length);
        //}
    }

    void MouseHandler()
    {
        if (Input.mousePresent)
        {
            /* Sets the first position of the mouse */
            if (m_OldMousePos.x == Mathf.Infinity)
            {
                m_OldMousePos = Input.mousePosition;
                m_MousePos = m_OldMousePos;
                return;
            }

            /* Gets current position of the mouse */
            m_MousePos = Input.mousePosition;

            /* Updates the mouse position if different than previous one */
            if (m_OldMousePos != m_MousePos)
            {
                UnityEngine.Vector3 offset = m_OldMousePos - m_MousePos;
                m_OldMousePos = m_MousePos;

                offset *= -m_Sensitivity;
                m_Yaw += offset.x;
                m_Pitch -= offset.y;
            }
        }
    }

    void StickHandler()
    {
        //if (m_Controller.Length != 0)
        //{
        //    if (m_Controller.Length == 33)
        //    {
        //        if (Input.GetAxis("HorizontalControllerR") > 0.1 || Input.GetAxis("HorizontalControllerR") < -0.1)
        //            m_Yaw += Input.GetAxis("HorizontalControllerR") * m_Sensitivity;

        //        if (Input.GetAxis("VerticalControllerR") > 0.1 || Input.GetAxis("VerticalControllerR") < -0.1)
        //            m_Pitch += Input.GetAxis("VerticalControllerR") * m_Sensitivity;
        //    }
        //    else if (m_Controller.Length == 19)
        //    {
        //        if (Input.GetAxis("HorizontalControllerRPS4") > 0.1 || Input.GetAxis("HorizontalControllerRPS4") < -0.1)
        //            m_Yaw += Input.GetAxis("HorizontalControllerRPS4") * m_Sensitivity;

        //        if (Input.GetAxis("VerticalControllerRPS4") > 0.1 || Input.GetAxis("VerticalControllerRPS4") < -0.1)
        //            m_Pitch += Input.GetAxis("VerticalControllerRPS4") * m_Sensitivity;
        //    }
        //}

        m_Yaw += m_Controller.rightStick.value.x * m_Sensitivity;
        m_Pitch -= m_Controller.rightStick.value.y * m_Sensitivity;

        //Debug.Log("Right stick horizontal: " + Input.GetAxis("HorizontalControllerR") + "\nRight stick vertical: " + Input.GetAxis("VerticalControllerR"));
    }

    // Update is called once per frame
    void Update()
    {
        float PrevYaw = m_Yaw;

        MouseHandler();
        StickHandler();

        /* Clamps the vertical angle to avoid inversion of camera */
        m_Pitch = m_Pitch > 89 ? 89 : (m_Pitch < -89 ? -89 : m_Pitch);

        if (!(!m_Cane.GetIsColliding() || (m_Cane.GetIsColliding() && Mathf.Abs(m_Yaw) - Mathf.Abs(PrevYaw) > 0)))
        {
            m_Yaw = PrevYaw;
        }
        
        transform.eulerAngles = new UnityEngine.Vector3(m_Pitch, m_Yaw, 0f);
    }
}
