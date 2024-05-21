using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Movement Settings")]
    /* Player's speed */
    [SerializeField]
    [Range(0f, 10f)]
    [Tooltip("Player's speed")]
    private float m_Speed = 5f;
    ///* Player's jump height */
    //[SerializeField]
    //[Range(10f, 50f)]
    //private float m_JumpHeight = 5f;
    [SerializeField]
    [Range(0f, 2f)]
    [Tooltip("Time between each footstep (in seconds)")]
    private float m_DeltaFootstep = 1f;

    private bool m_IsFootstepPlaying = false;

    private float m_PlayerHeight = 0f;

    ///* Player is grounded or not */
    //private bool m_OnGround = true;

    /* Horizontal angle to calculate player's direction */
    private float m_YawAngle = 0f;
    /* Player's direction */
    private Vector3 m_Direction = Vector3.zero;
    public Vector3 GetDir()
    {
        return m_Direction;
    }

    /* Camera */
    private CameraController m_CameraController;
    private Gamepad m_Controller;

    private Cane m_Cane;
    private bool m_IsCaneColliding = false;

    private Scanner m_Scanner;
    [Header("Footsteps Scanner Settings")]
    [SerializeField]
    [Tooltip("Color of the wave")]
    private Color m_Color = Color.white;
    [SerializeField]
    [Tooltip("Number of waves to generate when taking a step")]
    private ushort m_NumberWaves = 1;
    [SerializeField]
    [Tooltip("Acceleration curve of the wave")]
    private ParticleSystem.MinMaxCurve m_AnimationCurve;
    [SerializeField]
    [Range(0f, 1f)]
    [Tooltip("Speed of the wave (as a percentage, 1 is 100%)")]
    private float m_WaveSpeed = 1f;
    [SerializeField]
    [Tooltip("Time the wave is visible (in seconds)")]
    private float m_Lifetime = 1f;
    [SerializeField]
    [Tooltip("Final size of the wave")]
    private float m_Scale = 10f;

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

        m_PlayerHeight = transform.position.y;
    }

    //private void OnCollisionEnter(Collision collision)
    //{
    //    /* Grounds the player if the collision was on its feet */
    //    float epsilon = transform.localScale.y / 2;
    //    if (transform.position.y >= collision.GetContact(0).point.y - epsilon &&
    //        transform.position.y <= collision.GetContact(0).point.y + epsilon)
    //        m_OnGround = true;
    //}

    //Coroutine footsteps
    private IEnumerator Footsteps()
    {
        if (m_IsFootstepPlaying)
            yield break;

        m_IsFootstepPlaying = true;

        Vector3 wavePosition = transform.position - new Vector3(0f, m_PlayerHeight, 0f);

        if (m_NumberWaves == 1)
            m_Scanner.CreateScanner(wavePosition);
        else if (m_NumberWaves > 1)
            StartCoroutine(m_Scanner.CreateMultipleScanner(wavePosition, m_NumberWaves));
            
        yield return new WaitForSeconds(m_DeltaFootstep);

        m_IsFootstepPlaying = false;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 movement = Vector3.zero;
        m_YawAngle = m_CameraController.GetYaw() * Mathf.PI / 180;
        m_Direction = new Vector3(Mathf.Sin(m_YawAngle), 0f, Mathf.Cos(m_YawAngle)).normalized;

        m_IsCaneColliding = m_Cane.GetIsColliding();

        //////////Input handling
        if (!m_IsCaneColliding)
        {
            /* Movement */
            if (Input.GetKey(KeyCode.W))
                movement += m_Direction * m_Speed;
            if (Input.GetKey(KeyCode.A))
                movement += Vector3.Cross(m_Direction, Vector3.up) * m_Speed;
            if (Input.GetKey(KeyCode.D))
                movement -= Vector3.Cross(m_Direction, Vector3.up) * m_Speed;

            //if (Input.GetAxis("VerticalControllerL") != 0 && Input.GetAxis("VerticalControllerL") >= 0)
            //    movement += m_Direction * m_Speed * Input.GetAxis("VerticalControllerL");
            //if (Input.GetAxis("HorizontalControllerL") != 0)
            //    movement += Vector3.Cross(m_Direction, Vector3.up) * m_Speed * Input.GetAxis("HorizontalControllerL");
            if (m_Controller.leftStick.value.y > 0)
                movement += m_Direction * m_Speed * m_Controller.leftStick.value.y;
            if (m_Controller.leftStick.value.x != 0)
                movement -= Vector3.Cross(m_Direction, Vector3.up) * m_Speed * m_Controller.leftStick.value.x;
        }

        if (Input.GetKey(KeyCode.S))
            movement -= m_Direction * m_Speed;
        if (m_Controller.leftStick.value.y < 0)
            movement += m_Direction * m_Speed * m_Controller.leftStick.value.y;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S) ||
            Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D) ||
            m_Controller.leftStick.value.y != 0 || m_Controller.leftStick.value.x != 0)
        {
            StartCoroutine(Footsteps());
        }

        ///* Jump */
        //if (Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.Space) && m_OnGround)
        //{
        //    m_Body.AddForce(transform.up * m_JumpHeight, ForceMode.Impulse);
        //    m_OnGround = false;
        //}

        //////////

        /* Moves the player */
        transform.Translate(movement * Time.deltaTime);
    }
}
