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
    private float m_Height;                 /* Height where the character holds the cane (in meters) */
    [SerializeField] 
    [Range(0.5f, 1.5f)] 
    [Tooltip ("Distance from the player, where the cane is touching the ground (in meters)")]
    private float m_Distance;               /* Distance from the player, where the cane is touching the ground (in meters) */
    [SerializeField]
    [Tooltip ("Player to follow")]
    private GameObject m_Player;            /* Player to follow */
    [SerializeField]
    [Tooltip("Possibility to activate/de-activate idle sonar")]
    private bool m_IsIdleSonarOn = true;    /* Possibility to activate/de-activate idle sonar */

    ////////////////////////////////////////////////////////////

    private float m_ConstArmAngle = 0f;         /* Const/Base angle between the cane and the character (in degrees) */
    private float m_ArmAngle = 0f;              /* Angle between the cane and the character (in degrees) */
    private float m_YawAngle = 0f;              /* Added yaw angle for swing and rattling of the cane (in degrees) */
    private float m_CurrentYawLimit = 5f;       /* Current yaw angle limit */

    private float m_Size = 0f;                  /* Size of the cane (in meters) */

    private float m_ConstVerticalOffset = 0f;   /* Const/base vertical offset between the player's position and the size of the cane */
    private float m_VerticalOffset = 0f;        /* Vertical offset between the player's position and the size of the cane */
    private float m_HorizontalOffset = -0.15f;  /* Horizontal offset between the player's and the cane's position */

    private CameraController m_Camera;          /* Camera */

    private Player m_PlayerScript;              /* Player's script */     
    
    private Gamepad m_Controller;               /* Controller */

    private bool m_IsPlaying = false;           /* Boolean to check if the sonar is playing */

    private bool m_IsColliding = false;         /* Boolean to check for collisions with objects */

    private float m_HoldingCaneUpPower = 0f;    /* Boolean to check if the cane is currently up or on the floor */

    private bool m_SlamOn = false;              /* Boolean to check if the next sonar is a slam or not */

    private float m_BaseRattleSpeed = 0f;

    private bool m_SwingDirection = false;       /* Boolean to check the direction of the swing (false = outwards, true = inwards) */

    private Material m_Material;
    
    // IsColliding getter
    public bool GetIsColliding()
    {
        return m_IsColliding; 
    }

    ////////////////////////////////////////////////////////////

    private Scanner m_Scanner;                          /* Scanner script */
    [Header("Rolling Scanner Settings")]
    [SerializeField]
    [Tooltip("Color of the wave")]
    private Color m_Color = Color.white;                /* Color of the wave */
    [SerializeField]
    [Tooltip("Number of waves to generate when the cane is rolling")]
    private ushort m_NumberWaves = 3;                   /* Number of waves to generate when the cane is rolling */
    [SerializeField]
    [Tooltip("Acceleration curve of the wave")]
    private ParticleSystem.MinMaxCurve m_AnimationCurve;/* Acceleration curve of the wave */
    [SerializeField]
    [Range(0.1f, 1f)]
    [Tooltip("Speed of the wave (as a percentage, 1 is 100%)")]
    private float m_WaveSpeed = 1f;                     /* Speed of the wave (as a percentage, 1 is 100%) */
    [SerializeField]
    [Tooltip("Time the wave is visible (in seconds)")]
    private float m_Lifetime = 0.8f;                      /* Time the wave is visible (in seconds) */
    [SerializeField]
    [Tooltip("Final size of the wave")]
    private float m_Scale = 10f;                        /* Final size of the wave */
    [SerializeField]
    [Range(0.1f, 2f)]
    [Tooltip("Time between each cane echo (in seconds)")]
    private float m_DeltaScanner = 1f;                  /* Time between each cane echo (in seconds) */
    [SerializeField]
    [Range(0.1f, 10f)]
    [Tooltip("Power of the collision wave, in relation to the player's speed")]
    private float m_CollisionPowerFactor = 1f;          /* Power of the collision wave, in relation to the player's speed */
    [SerializeField]
    [Range(0.1f, 1f)]
    [Tooltip("Speed of the wave created when colliding with something (as a percentage, 1 is 100%)")]
    private float m_CollisionWaveSpeed = 1f;            /* Speed of the wave created when colliding with something (as a percentage, 1 is 100%) */

    ////////////////////////////////////////////////////////////

    [Header("Cane Features Settings")]
    [SerializeField]
    [Range(0f, 1f)]
    [Tooltip("Vibration power when colliding with an object")]
    private float m_VibrationPower = 0.5f;  /* Vibration power when colliding with an object */
    [SerializeField]
    [Range(1f, 100f)]
    [Tooltip("Speed of the action of lifting the cane up")]
    private float m_LiftUpSpeed = 5f;       /* Speed of the action of lifting the cane up */
    [SerializeField]
    [Range(1f, 180f)]
    [Tooltip("Maximum angle possible when lifting the cane")]
    private float m_LiftMaxAngle = 90f;     /* Maximum angle possible when lifting the cane */
    [SerializeField]
    [Range(1f, 10f)]
    [Tooltip("Speed of the action of lifting the cane up")]
    private float m_SlamSpeed = 5f;         /* Speed of the action of slamming the cane on the ground */
    [SerializeField]
    [Range(0.0f, 1f)]
    [Tooltip("Power of the slam in relation to the angle the cane is held at")]
    private float m_SlamPowerFactor = 0.5f; /* Power of the slam in relation to the angle the cane is held at */
    [SerializeField]
    [Range(1f, 50f)]
    [Tooltip("Speed of the action of fanning the cane")]
    private float m_RattleSpeed = 10f;          /* Speed of the action of fanning the cane */
    [SerializeField]
    [Tooltip("Speed of the action of swing the cane left or right")]
    private float m_SwingSpeed = 20f;          /* Speed of the action of swing the cane left or right */
    [SerializeField]
    [Range(10f, 90f)]
    [Tooltip("Rattle/Swing angle limit")]
    private float m_ConstYawLimit = 45f;  /* Rattle/Swing angle limit */

    // Start is called before the first frame update
    void Start()
    {
        /* Ignoring collisions between cane and player */
        Physics.IgnoreLayerCollision(3, 6);

        /* Fetching components */
        m_Camera = FindObjectOfType<CameraController>();
        m_Controller = Singleton<ControllerManager>.Instance.UsedController;
        m_Scanner = GetComponent<Scanner>();
        m_Material = GetComponent<Renderer>().material;
        m_PlayerScript = m_Player.GetComponent<Player>();

        /* Setting the cane's parameters */
        m_Size = Mathf.Sqrt(m_Distance * m_Distance + m_Height * m_Height); /* Pythagoras */
        m_ConstArmAngle = Mathf.Asin(m_Distance / m_Size) * 180 / Mathf.PI;
        m_ArmAngle = m_ConstArmAngle;
        m_ConstVerticalOffset = m_Player.transform.position.y - m_Size;
        m_VerticalOffset = m_ConstVerticalOffset;
        m_BaseRattleSpeed = m_RattleSpeed;

        /* Setting the cane's transformation matrix */
        transform.localPosition = new Vector3(0f, m_Height, 1f);
        transform.eulerAngles = new Vector3(-m_ArmAngle, m_Camera.GetYaw(), 0f);
        //transform.localScale = new Vector3(0.1f, m_Size, 0.1f);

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
        /* Allowing some time between waves part 1 */
        if (m_IsPlaying)
            yield break;

        m_IsPlaying = true;

        /* Creating 1 or multiple waves at once depending on parameters */
        if (m_NumberWaves == 1)
            m_Scanner.CreateScanner(contactPoint);
        else if (m_NumberWaves > 1)
            StartCoroutine(m_Scanner.CreateMultipleScanner(contactPoint, m_NumberWaves));

        /* Allowing some time between waves part 2 */
        yield return new WaitForSeconds(m_DeltaScanner);

        m_IsPlaying = false;

    }

    private void OnCollisionEnter(Collision collision)
    {
        float currentSpeed = m_CollisionPowerFactor;

        /* Entering colliding state */
        if (collision.gameObject.layer == 8)
        {
            if (m_Controller != null)
                currentSpeed *= (m_Controller.leftStick.magnitude != 0 ? m_Controller.leftStick.magnitude : 1f);
            else
                currentSpeed *= 1f;

            m_IsColliding = true;

            StartCoroutine(m_Scanner.CreateMultipleScannerParameterized(collision.GetContact(0).point, 
                (ushort)currentSpeed, currentSpeed * m_Scale, currentSpeed * m_Lifetime, m_CollisionWaveSpeed));
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        /* Creating waves corresponding to the power of the cane slam */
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
        /* Vibrating the controller if colliding with an object */
        else if (collision.gameObject.layer == 8 && m_Controller != null)
            m_Controller.SetMotorSpeeds(m_VibrationPower, m_VibrationPower * 1.5f);

        /* Creating sonar if cane is on the ground */
        if (m_HoldingCaneUpPower == 0f && m_IsIdleSonarOn)
            StartCoroutine(CaneSonar(collision.GetContact(0).point));
    }

    private void OnCollisionExit(Collision collision)
    {
        /* Exiting colliding state */
        if (collision.gameObject.layer == 8)
        { 
            m_IsColliding = false;

            if (m_Controller != null)
                m_Controller.SetMotorSpeeds(0f, 0f);
        }
    }

    public void ChangeColor(Color color)
    {
        m_Material.SetColor("_FresnelColor", color);
    }

    private IEnumerator CaneHoldSlam()
    {
        if (!m_PlayerScript.CanSlam())
            yield break;

        float accumulator = 0f;

        /* Holds cane up */
        if (Input.GetKey(KeyCode.T) || (m_Controller != null && (m_Controller.buttonNorth.isPressed || m_Controller.buttonWest.isPressed)))
        {
            if (m_ArmAngle < m_LiftMaxAngle)
            {
                m_ArmAngle += m_LiftUpSpeed * Time.deltaTime;
                /* 0.01234 is the difference of cosines between 2 consecutive angles i.e. cos(45) - cos(46) = 0.01234 */
                /* Dividing by half of the cane's size because the transformation matrix is relative to the center of the cane */
                m_VerticalOffset -= (0.01234f * m_LiftUpSpeed) / (m_Size * 0.5f) * Time.deltaTime;
                m_HoldingCaneUpPower += m_LiftUpSpeed * Time.deltaTime * m_SlamPowerFactor;
            }
        }
        /* Slams cane down */
        else if ((Input.GetKeyUp(KeyCode.T) || (m_Controller != null && !m_Controller.buttonNorth.isPressed)) 
             && m_HoldingCaneUpPower > 0)
        {
            /* Lerps back to default position */
            while (accumulator < 1f)
            {
                m_ArmAngle = Mathf.Lerp(m_ArmAngle, m_ConstArmAngle, accumulator);
                m_VerticalOffset = Mathf.Lerp(m_VerticalOffset, m_ConstVerticalOffset, accumulator);
                accumulator += Time.deltaTime * m_SlamSpeed;
                yield return null;
            }

            m_ArmAngle = m_ConstArmAngle;
            m_VerticalOffset = m_ConstVerticalOffset;
            m_SlamOn = true;
            ChangeColor(Color.white);
            m_PlayerScript.StepCounter = 0;
        }
    }

    private IEnumerator CaneSwingRattle()
    {
        if (m_HoldingCaneUpPower > 0)
            yield break;

        float accumulator = 0f;

        /* Rattle */
        if ((Input.GetKey(KeyCode.E) && Input.GetKey(KeyCode.Q) 
        || (m_Controller != null && m_Controller.leftTrigger.isPressed && m_Controller.rightTrigger.isPressed)) 
        && !m_IsColliding)
        {
            /* Changes swing direction */
            if (m_YawAngle < (-m_CurrentYawLimit > -m_ConstYawLimit ? -m_CurrentYawLimit : -m_ConstYawLimit)
            || m_YawAngle > (m_CurrentYawLimit < m_ConstYawLimit ? m_CurrentYawLimit : m_ConstYawLimit))
            {
                switch (m_SwingDirection)
                {
                    case false:
                        /* Security set (avoiding multiple iterations of the following "if" statement) */
                        m_YawAngle = -m_CurrentYawLimit;

                        if (-m_CurrentYawLimit > -m_ConstYawLimit)
                        {
                            m_CurrentYawLimit += 5f;
                            m_RattleSpeed += 5f;
                        }

                        break;
                    case true:
                        /* Security set (avoiding multiple iterations of the previous "if" statement) */
                        m_YawAngle = m_CurrentYawLimit;

                        break;
                }

                m_SwingDirection = !m_SwingDirection;
            }

            m_YawAngle += m_RattleSpeed * Time.deltaTime * (m_SwingDirection ? 1 : -1);
            /* 0.01234 is the difference of cosines between 2 consecutive angles i.e. cos(45) - cos(46) = 0.01234 */
            /* Dividing by half of the cane's size because the transformation matrix is relative to the center of the cane */
            m_HorizontalOffset -= (0.01234f * m_RattleSpeed) / (m_Size * 0.5f) * Time.deltaTime * (m_SwingDirection ? 1 : -1);

            yield break;
        }
        /* Swing left */
        else if ((Input.GetKey(KeyCode.Q) || (m_Controller != null && m_Controller.leftTrigger.isPressed)) && !m_IsColliding &&
            m_YawAngle > -m_ConstYawLimit)
        {
            m_YawAngle -= m_SwingSpeed * Time.deltaTime;
            /* 0.01234 is the difference of cosines between 2 consecutive angles i.e. cos(45) - cos(46) = 0.01234 */
            /* Dividing by half of the cane's size because the transformation matrix is relative to the center of the cane */
            m_HorizontalOffset += (0.01234f * m_SwingSpeed) / (m_Size * 0.5f) * Time.deltaTime;

            yield break;
        }
        /* Swing right */
        else if ((Input.GetKey(KeyCode.E) || (m_Controller != null && m_Controller.rightTrigger.isPressed)) && !m_IsColliding &&
            m_YawAngle < m_ConstYawLimit)
        {
            m_YawAngle += m_SwingSpeed * Time.deltaTime;
            /* 0.01234 is the difference of cosines between 2 consecutive angles i.e. cos(45) - cos(46) = 0.01234 */
            /* Dividing by half of the cane's size because the transformation matrix is relative to the center of the cane */
            m_HorizontalOffset -= (0.01234f * m_SwingSpeed) / (m_Size * 0.5f) * Time.deltaTime;

            yield break;
        }
        else if (m_YawAngle != 0)
        {
            /* Lerps back to default position */
            while (accumulator < 1f)
            {
                accumulator += Time.deltaTime * 2;

                m_YawAngle = Mathf.Lerp(m_YawAngle, 0f, accumulator);
                m_HorizontalOffset = Mathf.Lerp(m_HorizontalOffset, -0.15f, accumulator);

                yield return null;
            }

            m_YawAngle = 0f;
            m_HorizontalOffset = -0.15f;
            m_RattleSpeed = m_BaseRattleSpeed;
            m_CurrentYawLimit = 5f;
        }
    }

    // Update is called once per frame
    void Update()
    {
        //////////Input handling

        StartCoroutine(CaneHoldSlam());
        StartCoroutine(CaneSwingRattle());

        //////////

        float cameraYaw = m_Camera.GetYaw();
        float cameraYawRad = cameraYaw * Mathf.PI / 180;

        /* Updates the cane's position and angle */
        transform.position = m_Player.transform.position 
            - new Vector3(m_HorizontalOffset * Mathf.Cos(cameraYawRad), m_VerticalOffset, m_HorizontalOffset * -Mathf.Sin(cameraYawRad)) 
            + m_Player.GetComponent<Player>().GetDir() * m_Size;
        transform.eulerAngles = new Vector3(-m_ArmAngle, cameraYaw + m_YawAngle, -15f);
    }
}
