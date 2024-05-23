using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.InputSystem;

public class Cane : MonoBehaviour
{
    [Header("Position Settings")]
    [SerializeField]
    [Range(0.5f, 1.5f)] 
    [Tooltip ("Height where the character holds the cane (in meters)")]
    private float m_Height;         /* Height where the character holds the cane (in meters) */
    [SerializeField] 
    [Range(0.5f, 1.5f)] 
    [Tooltip ("Distance from the player, where the cane is touching the ground (in meters)")]
    private float m_Distance;       /* Distance from the player, where the cane is touching the ground (in meters) */
    [SerializeField]
    [Tooltip ("Player to follow")]
    private GameObject m_Player;    /* Player to follow */

    ////////////////////////////////////////////////////////////

    private float m_ConstAngle = 0f;        /* Const/Base angle between the cane and the character (in degrees) */
    private float m_Angle = 0f;             /* Angle between the cane and the character (in degrees) */

    private float m_Size = 0f;              /* Size of the cane (in meters) */

    private float m_ConstOffset = 0f;       /* Const/base vertical offset between the player's position and the size of the cane */
    private float m_Offset = 0f;            /* Vertical offset between the player's position and the size of the cane */

    private CameraController m_Camera;      /* Camera */
    
    private bool m_IsPlaying = false;       /* Boolean to check if the sonar is playing */

    private bool m_IsColliding = false;     /* Boolean to check for collisions with objects */

    private float m_HoldingCaneUpPower = 0f;/* Boolean to check if the cane is currently up or on the floor */

    private bool m_SlamOn = false;          /* Boolean to check if the next sonar is a slam or not */
    
    // IsColliding getter
    public bool GetIsColliding()
    {
        return m_IsColliding; 
    }

    ////////////////////////////////////////////////////////////

    private Scanner m_Scanner;                              /* Scanner script */
    [Header("Rolling Scanner Settings")]
    [SerializeField]
    [Tooltip("Color of the wave")]
    private Color m_Color = Color.white;                    /* Color of the wave */
    [SerializeField]
    [Tooltip("Number of waves to generate when the cane is rolling")]
    private ushort m_NumberWaves = 3;                       /* Number of waves to generate when the cane is rolling */
    [SerializeField]
    [Tooltip("Acceleration curve of the wave")]
    private ParticleSystem.MinMaxCurve m_AnimationCurve;    /* Acceleration curve of the wave */
    [SerializeField]
    [Range(0f, 1f)]
    [Tooltip("Speed of the wave (as a percentage, 1 is 100%)")]
    private float m_WaveSpeed = 1f;                         /* Speed of the wave (as a percentage, 1 is 100%) */
    [SerializeField]
    [Tooltip("Time the wave is visible (in seconds)")]
    private float m_Lifetime = 1f;                          /* Time the wave is visible (in seconds) */
    [SerializeField]
    [Tooltip("Final size of the wave")]
    private float m_Scale = 10f;                            /* Final size of the wave */
    [SerializeField]
    [Range(0f, 2f)]
    [Tooltip("Time between each cane echo (in seconds)")]
    private float m_DeltaScanner = 1f;                      /* Time between each cane echo (in seconds) */

    ////////////////////////////////////////////////////////////

    [Header("Cane Features Settings")]
    [SerializeField]
    [Tooltip("Vibration power when colliding with an object")]
    [Range(0f, 1f)]
    private float m_VibrationPower = 0.5f;  /* Vibration power when colliding with an object */
    [SerializeField]
    [Tooltip("Speed of the action of lifting the cane up")]
    [Range(1f, 5f)]
    private float m_LiftUpSpeed = 1f;       /* Speed of the action of lifting the cane up */
    [SerializeField]
    [Tooltip("Speed of the action of lifting the cane up")]
    [Range(1f, 5f)]
    private float m_SlamSpeed = 1f;       /* Speed of the action of slamming the cane on the ground */

    // Start is called before the first frame update
    void Start()
    {
        /* Ignoring collisions between cane and player */
        Physics.IgnoreLayerCollision(3, 6);

        /* Fetching components */
        m_Camera = FindObjectOfType<CameraController>();
        m_Scanner = GetComponent<Scanner>();

        /* Setting the cane's parameters */
        m_Size = Mathf.Sqrt(m_Distance * m_Distance + m_Height * m_Height); /* Pythagoras */
        m_ConstAngle = Mathf.Asin(m_Distance / m_Size) * 180 / Mathf.PI;
        m_Angle = m_ConstAngle;
        m_ConstOffset = m_Player.transform.position.y - m_Size;
        m_Offset = m_ConstOffset;

        /* Setting the cane's transformation matrix */
        transform.localPosition = new Vector3(0f, m_Height, 1f);
        transform.eulerAngles = new Vector3(-m_Angle, m_Camera.GetYaw(), 0f);
        transform.localScale = new Vector3(0.1f, m_Size, 0.1f);

        /* Setting scanner parameters */
        m_Scanner.Size = m_Scale;
        m_Scanner.LifeTime = m_Lifetime;
        m_Scanner.Speed = m_WaveSpeed;
        m_Scanner.AnimationCurve = m_AnimationCurve;
        m_Scanner.Color = m_Color;
    }

    // Creates a "echo" wave at a point in space
    private IEnumerator CaneSonar(Vector3 contactPoint)
    {
        if (m_IsPlaying)
            yield break;

        m_IsPlaying = true;

        if (m_NumberWaves == 1)
            m_Scanner.CreateScanner(contactPoint);
        else if (m_NumberWaves > 1)
            StartCoroutine(m_Scanner.CreateMultipleScanner(contactPoint, m_NumberWaves));

        yield return new WaitForSeconds(m_DeltaScanner);

        m_IsPlaying = false;

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == 8)
            m_IsColliding = true;
    }

    private void OnCollisionStay(Collision collision)
    {
        if (m_SlamOn)
        {
            StartCoroutine(m_Scanner.CreateMultipleScannerParameterized(collision.GetContact(0).point, 
                (ushort)(m_NumberWaves * m_HoldingCaneUpPower),
                m_Scale * m_HoldingCaneUpPower,
                m_Lifetime,
                (m_WaveSpeed * m_HoldingCaneUpPower > 1f ? 1f : m_WaveSpeed * m_HoldingCaneUpPower)));

            m_SlamOn = false;
            m_HoldingCaneUpPower = 0f;
        }
        else if (collision.gameObject.layer == 7)
            StartCoroutine(CaneSonar(collision.GetContact(0).point));
        else if (collision.gameObject.layer == 8 && Gamepad.current != null)
            Gamepad.current.SetMotorSpeeds(m_VibrationPower, m_VibrationPower * 1.5f);
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.layer == 8 && Gamepad.current != null)
        { 
            m_IsColliding = false;
            Gamepad.current.SetMotorSpeeds(0f, 0f);
        }
    }

    private IEnumerator KeyboardHandler()
    {
        float accumulator = 0f;

        if (Input.GetKey(KeyCode.T))
        {
            m_Angle += m_LiftUpSpeed * Time.deltaTime;
            /* 0.01234 is the difference of cosines between 2 consecutive angles i.e. cos(45) - cos(46) = 0.01234 */
            /* Dividing by half of the cane's size because the transformation matrix is relative to the center of the cane */
            m_Offset -= (0.01234f * m_LiftUpSpeed) / (m_Size * 0.5f) * Time.deltaTime;
            m_HoldingCaneUpPower += Time.deltaTime;
        }
        else if (Input.GetKeyUp(KeyCode.T) && m_HoldingCaneUpPower > 0)
        {
            while (accumulator < 1f)
            {
                m_Angle = Mathf.Lerp(m_Angle, m_ConstAngle, accumulator);
                m_Offset = Mathf.Lerp(m_Offset, m_ConstOffset, accumulator);
                accumulator += Time.deltaTime * m_SlamSpeed;
                yield return null;
            }

            m_Angle = m_ConstAngle;
            m_Offset = m_ConstOffset;
            m_SlamOn = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        //////////Input handling

        StartCoroutine(KeyboardHandler());

        //////////

        /* Updates the cane's position and angle */
        transform.position = m_Player.transform.position - new Vector3(-0.15f, m_Offset, 0f) + m_Player.GetComponent<Player>().GetDir() * m_Size;
        transform.eulerAngles = new Vector3(-m_Angle, m_Camera.GetYaw(), -15f);
    }
}
