using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using UnityEngine.UIElements;

public class Grabbable : MonoBehaviour
{
    private Rigidbody m_Rigidbody;

    ////////////////////////////////////////////////////////////

    private Scanner m_Scanner;                              /* Scanner script */
    [Header("Rolling Scanner Settings")]
    [SerializeField]
    [Tooltip("Color of the wave")]
    private Color m_Color = Color.white;                    /* Color of the wave */
    [SerializeField]
    [Tooltip("Number of waves to generate when the cane is rolling")]
    private ushort m_NumberWaves = 3;                       /* Number of waves to generate when the object is thrown on the floor */
    [SerializeField]
    [Tooltip("Acceleration curve of the wave")]
    private ParticleSystem.MinMaxCurve m_AnimationCurve;    /* Acceleration curve of the wave */
    [SerializeField]
    [Range(0.1f, 1f)]
    [Tooltip("Speed of the wave (as a percentage, 1 is 100%)")]
    private float m_WaveSpeed = 1f;                         /* Speed of the wave (as a percentage, 1 is 100%) */
    [SerializeField]
    [Tooltip("Time the wave is visible (in seconds)")]
    private float m_Lifetime = 1f;                          /* Time the wave is visible (in seconds) */
    [SerializeField]
    [Tooltip("Final size of the wave")]
    private float m_Scale = 10f;                            /* Final size of the wave */
    [SerializeField]
    [Range(0.1f, 10f)]
    [Tooltip("Power of the collision wave, in relation to the player's speed")]
    private float m_CollisionPowerFactor = 5f;              /* Power of the collision wave, in relation to the object's mass */
    [SerializeField]
    [Range(0.1f, 5f)]
    [Tooltip("Cooldown of the collision")]
    private float m_CollisionCoolDown = 1f;                 /* Cooldown of the collision */

    private float m_Cooldown;                               /* Current cooldown timer */

    // Start is called before the first frame update
    void Start()
    {
        /* Fetching components */
        m_Rigidbody = GetComponent<Rigidbody>();
        m_Scanner = GetComponent<Scanner>();

        /* Setting scanner parameters */
        m_Scanner.Size = m_Scale;
        m_Scanner.LifeTime = m_Lifetime;
        m_Scanner.Speed = m_WaveSpeed;
        m_Scanner.AnimationCurve = m_AnimationCurve;
        m_Scanner.Color = m_Color;

        m_CollisionPowerFactor *= m_Rigidbody.mass;

        m_Cooldown = m_CollisionCoolDown;
    }

    // Creates a "echo" wave at a point in space
    private void ObjectSonar(Vector3 contactPoint)
    {
        /* Creating 1 or multiple waves at once depending on parameters */
        if (m_NumberWaves == 1)
            m_Scanner.CreateScanner(contactPoint);
        else if (m_NumberWaves > 1)
            StartCoroutine(m_Scanner.CreateMultipleScanner(contactPoint, m_NumberWaves));

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (m_Cooldown > 0f) 
            return;

        /* Entering colliding state */
        if (collision.gameObject.layer == 8 || collision.gameObject.layer == 7)
        {
            StartCoroutine(m_Scanner.CreateMultipleScannerParameterized(collision.GetContact(0).point,
                (ushort)m_CollisionPowerFactor, m_CollisionPowerFactor * m_Scale, m_CollisionPowerFactor * m_Lifetime, m_WaveSpeed));

            m_Cooldown = m_CollisionCoolDown;
        }
    }
    
    // Update is called once per frame
    void Update()
    {
        if (m_Cooldown > 0f)
            m_Cooldown -= Time.deltaTime;
    }
}
