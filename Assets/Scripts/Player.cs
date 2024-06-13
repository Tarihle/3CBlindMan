using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField]
    [Range(0f, 10f)]
    [Tooltip("Player's speed")]
    private float m_Speed = 5f;         /* Player's speed */
    [SerializeField]
    [Range(0f, 2f)]
    [Tooltip("Time between each footstep (in seconds)")]
    private float m_DeltaFootstep = 1f; /* Time between each footstep (in seconds) */
    [SerializeField]
    [Tooltip("Number of steps to enable cane slam")]
    private uint m_StepObjective = 1;   /* Number of steps to enable cane slam */
    [SerializeField]
    [Tooltip("Slam activated color")]
    Color m_SlamColor = Color.yellow;   /* Slam activated color */

    ////////////////////////////////////////////////////////////

    private bool m_IsFootstepPlaying = false;   /* Boolean to check if the footsteps are playing */

    private float m_PlayerHeight = 0f;          /* Player's height */

    private Gamepad m_Controller;               /* Controller */

    private Cane m_Cane;                        /* Cane */
    private bool m_IsCaneColliding = false;     /* Boolean to check if the cane is currently colliding with an object */

    private CameraController m_CameraController;/* Camera */
    private float m_YawAngle = 0f;              /* Horizontal angle to calculate player's direction */
    private Vector3 m_Direction = Vector3.zero; /* Player's direction */
    private Vector3 m_CamDir = Vector3.zero;    /* Camera's direction */
    // Direction getter
    public Vector3 GetDir()
    {
        return m_Direction;
    }

    private bool m_IsGrabbing = false;          /* Boolean to check if the player is currently grabbing an object */
    private GameObject m_GrabbedObject;         /* Grabbed object or null if none */

    private bool m_GrabButtonToggle = false;

    private bool m_CanMove = true;
    // CanMove getter
    public bool MovementEnabler
    {
        get { return m_CanMove; }

        set { m_CanMove = value; }
    }

    private bool m_CanRelease = true;

    private uint m_StepCounter = 0;             /* Step counter for cane slam cooldown */
    // StepCounter getter/setter
    public uint StepCounter
    {
        get { return m_StepCounter; }

        set { m_StepCounter = value; }
    }

    public bool CanSlam() 
    { 
        return (m_StepCounter >= m_StepObjective);
    }

    ////////////////////////////////////////////////////////////

    private Scanner m_Scanner;                              /* Scanner */
    [Header("Footsteps Scanner Settings")]
    [SerializeField]
    [Tooltip("Color of the wave")]
    private Color m_Color = Color.white;                    /* Color of the wave */
    [SerializeField]
    [Tooltip("Number of waves to generate when taking a step")]
    private ushort m_NumberWaves = 1;                       /* Number of waves to generate when taking a step */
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

    ////////////////////////////////////////////////////////////    

    [Header("Grab parameters")]
    //[SerializeField]
    //[Tooltip("Thickness of the raycast/Radius of the Deadzone sphere")]
    //[Range(0.1f, 5f)]
    //private float m_RaycastThickness = 1f;  /* Thickness of the raycast/Radius of the Deadzone sphere */
    [SerializeField]
    [Range(0.1f, 10f)]
    [Tooltip("Maximum distance to grab an object")]
    private float m_GrabDistance = 3f;      /* Maximum distance to grab an object */
    [SerializeField]
    [Range(0.1f, 10f)]
    [Tooltip("Distance the grabbed object is held at")]
    private float m_HoldDistance = 2f;      /* Distance the grabbed object is held at */
    [SerializeField]
    [Range(0.1f, 50f)]
    [Tooltip("Force at which grabbed object are thrown")]
    private float m_ThrowingForce = 10f; /* Force at which grabbed object are thrown */

    ////////////////////////////////////////////////////////////

    [Header("Events")]
    public UnityEvent OnFootstep;

    // Start is called before the first frame update
    void Start()
    {
        /* Fecthing components */
        m_CameraController = FindObjectOfType<CameraController>();
        m_Controller = Singleton<ControllerManager>.Instance.UsedController;
        m_Cane = FindObjectOfType<Cane>();
        m_Scanner = GetComponent<Scanner>();

        /* Setting scanner parameters */
        m_Scanner.Size = m_Scale;
        m_Scanner.LifeTime = m_Lifetime;
        m_Scanner.Speed = m_WaveSpeed;
        m_Scanner.AnimationCurve = m_AnimationCurve;
        m_Scanner.Color = m_Color;

        /* Setting player parameters */
        m_PlayerHeight = transform.position.y;
    }

    //Coroutine footsteps
    private IEnumerator Footsteps()
    {
        /* Allowing some time between waves/sounds part 1 */
        if (m_IsFootstepPlaying)
            yield break;

        m_IsFootstepPlaying = true;
        m_StepCounter += 1;

        /* Coordinates of the player on the ground */
        Vector3 wavePosition = transform.position - new Vector3(0f, m_PlayerHeight, 0f);

        /* Creating 1 or multiple waves at once depending on parameters */
        if (m_NumberWaves == 1)
            m_Scanner.CreateScanner(wavePosition);
        else if (m_NumberWaves > 1)
            StartCoroutine(m_Scanner.CreateMultipleScanner(wavePosition, m_NumberWaves));

        OnFootstep.Invoke();

        /* Allowing some time between waves/sounds part 2 */
        yield return new WaitForSeconds(m_DeltaFootstep);

        m_IsFootstepPlaying = false;
    }

    Vector3 KeyboardHandler()
    {
        Vector3 movement = Vector3.zero;
        if (!m_IsCaneColliding)
        {
            /* Movement */
            if (Input.GetKey(KeyCode.W))
                movement += m_Direction * m_Speed;
            if (Input.GetKey(KeyCode.A))
                movement += Vector3.Cross(m_Direction, Vector3.up) * m_Speed;
            if (Input.GetKey(KeyCode.D))
                movement -= Vector3.Cross(m_Direction, Vector3.up) * m_Speed;
        }

        if (Input.GetKey(KeyCode.S))
            movement -= m_Direction * m_Speed;

        StartCoroutine(Footsteps());

        return movement;
    }

    Vector3 StickHandler()
    {
        Vector3 movement = Vector3.zero;
        if (!m_IsCaneColliding)
        {
            /* Movement */
            if (m_Controller.leftStick.value.y > 0)
                movement += m_Direction * m_Speed * m_Controller.leftStick.value.y;
            if (m_Controller.leftStick.value.x != 0)
                movement -= Vector3.Cross(m_Direction, Vector3.up) * m_Speed * m_Controller.leftStick.value.x;
        }

        if (m_Controller.leftStick.value.y < 0)
            movement += m_Direction * m_Speed * m_Controller.leftStick.value.y;

        StartCoroutine(Footsteps());

        return movement;
    }

    private void GrabHandler()
    {
        if (m_GrabButtonToggle)
            return;

        if (Input.GetKeyDown(KeyCode.G) || (m_Controller != null && (m_Controller.buttonSouth.isPressed || m_Controller.buttonEast.isPressed)))
        {
            m_GrabButtonToggle = true;

            if (!m_IsGrabbing)
            {
                GrabObject();
            }
            else
            {
                ReleaseObject();
            }
        }

        if (m_Controller == null)
            m_GrabButtonToggle = false;
    }

    private void GrabObject()
    {
        int layerMask = 1 << 8; /* Ignores cane layer */

        RaycastHit hit;
        if (Physics.Raycast(transform.position + Vector3.up * 0.5f, m_CamDir, out hit, m_GrabDistance, layerMask) ||
            Physics.Raycast(transform.position + Vector3.up, m_CamDir, out hit, m_GrabDistance, layerMask) ||
            Physics.Raycast(transform.position + Vector3.up, m_CamDir, out hit, m_GrabDistance, layerMask) ||
            Physics.Raycast(transform.position + Vector3.up * 0.5f + Vector3.left * 0.5f, m_CamDir, out hit, m_GrabDistance, layerMask) ||
            Physics.Raycast(transform.position + Vector3.up * 0.5f + Vector3.right * 0.5f, m_CamDir, out hit, m_GrabDistance, layerMask))
        {
            //Debug.DrawRay(transform.position, dir * hit.distance);
            //Debug.Log("Hit" + hit.collider.gameObject.name);
            if (hit.collider.gameObject.GetComponent<Grabbable>() != null)
            {

                m_GrabbedObject = hit.collider.gameObject;
                m_GrabbedObject.GetComponent<Rigidbody>().isKinematic = true;
                m_GrabbedObject.GetComponent<Collider>().isTrigger = true;
                m_IsGrabbing = !m_IsGrabbing;
                m_GrabbedObject.GetComponent<ShaderChangeable>().ChangetoFresnel();

                Debug.Log("Grabbing object: " + m_GrabbedObject.name);

                if (m_GrabbedObject.name == "Cake")
                {
                    m_CanRelease = false;
                    m_GrabbedObject.GetComponent<Collider>().isTrigger = false;
                }
            }

            if (hit.collider.gameObject.GetComponent<SoundEmittingObject>() != null)
            {
                SoundEmittingObject emitter = hit.collider.gameObject.GetComponent<SoundEmittingObject>();
                emitter.EmitterEnabler = !emitter.EmitterEnabler;
            }
        }
        else
        {
            Debug.DrawRay(transform.position + Vector3.up * 0.5f, m_CamDir * m_GrabDistance, Color.red);
            Debug.Log("Did not Hit");
        }
    }

    private void ReleaseObject()
    {
        Debug.Log("Releasing object");

        if (m_GrabbedObject != null && m_CanRelease)
        {
            m_GrabbedObject.GetComponent<Rigidbody>().isKinematic = false;
            m_GrabbedObject.GetComponent<Collider>().isTrigger = false;
            StartCoroutine(m_GrabbedObject.GetComponent<ShaderChangeable>().ChangetoBase());
            m_GrabbedObject = null;
            m_IsGrabbing = !m_IsGrabbing;
        }
    }

    private void UpdateGrabbedObjectPosition()
    {
        if (m_GrabbedObject != null)
        {
            Vector3 newPosition = transform.position + Vector3.up * 0.5f + m_CamDir * m_HoldDistance;
            m_GrabbedObject.GetComponent<Rigidbody>().MovePosition(newPosition);
        }
    }

    private void ThrowHandler()
    {
        if (!m_IsGrabbing || !m_CanRelease)
            return;

        if ((Input.GetKeyDown(KeyCode.X) || m_Controller != null && (m_Controller.rightShoulder.isPressed || m_Controller.leftShoulder.isPressed))
        && m_GrabbedObject != null)
        {
            Debug.Log("Throwing object");

            m_GrabbedObject.GetComponent<Rigidbody>().isKinematic = false;
            m_GrabbedObject.GetComponent<Collider>().isTrigger = false;
            StartCoroutine(m_GrabbedObject.GetComponent<ShaderChangeable>().ChangetoBase());

            m_GrabbedObject.GetComponent<Rigidbody>().AddForce(m_CamDir * m_ThrowingForce, ForceMode.Impulse);
            m_GrabbedObject = null;
            m_IsGrabbing = !m_IsGrabbing;
        }
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 movement = Vector3.zero;
        m_YawAngle = m_CameraController.GetYaw() * Mathf.PI / 180;
        m_Direction = new Vector3(Mathf.Sin(m_YawAngle), 0f, Mathf.Cos(m_YawAngle)).normalized;
        float pitch = m_CameraController.GetPitch() * Mathf.PI / 180;
        m_CamDir = m_Direction;
        m_CamDir.y = Mathf.Sin(-pitch);

        m_IsCaneColliding = m_Cane.GetIsColliding();

        //////////Input handling

        if (m_Controller != null && !m_Controller.buttonSouth.isPressed)
            m_GrabButtonToggle = false;

        GrabHandler();
        ThrowHandler();

        if (m_CanMove)
        { 
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S) ||
                Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D))
                movement += KeyboardHandler();
            else if (m_Controller != null && (m_Controller.leftStick.value.y != 0 || m_Controller.leftStick.value.x != 0))
                movement += StickHandler();
        }

        //////////

        /* Moves the player */
        transform.Translate(movement * Time.deltaTime);

        if (m_IsGrabbing)
        {
            UpdateGrabbedObjectPosition();
        }
        if (m_StepCounter == m_StepObjective)
            m_Cane.ChangeColor(m_SlamColor);
    }
}
