using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Templated class to create singleton classes.</summary>
/// <typeparam name="T">Class you want to be singleton</typeparam>
public class Singleton<T> : MonoBehaviour where T : Component
{
    /* Class instance */
    private static T m_Instance;

    /* Instance getter (and setter if no gameobject with and instance of this class exists) */
    public static T Instance
    {
        get
        {
            if (m_Instance == null)
            {
                m_Instance = FindObjectOfType<T>();

                if (m_Instance == null)
                {
                    GameObject gO = new GameObject();
                    m_Instance = gO.AddComponent<T>();
                }
            }
            return m_Instance;
        }
    }
}
