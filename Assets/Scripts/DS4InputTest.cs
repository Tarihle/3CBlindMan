//InputTest.cs
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class DS4InputTest : MonoBehaviour
{
    private Gamepad m_Controller = null;
    private Transform m_Transform;

    void Start()
    {
        m_Controller = DS4Custom.GetController();
        m_Transform = transform;
    }

    void Update()
    {
        if (m_Controller == null)
        {
            try
            {
                m_Controller = DS4Custom.GetController();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }
        else
        {
            // Press circle button to reset rotation
            if (m_Controller.buttonEast.isPressed)
            {
                m_Transform.rotation = Quaternion.identity;
            }
            m_Transform.rotation *= DS4Custom.GetRotation(4000 * Time.deltaTime);
        }
    }
}
