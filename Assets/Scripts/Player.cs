using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;
using UnityEngine.Assertions;

public class Player : MonoBehaviour
{
    [Header("Movement Settings")]
    /* Player's speed */
    [SerializeField]
    [Range(0f, 10f)]
    private float m_Speed = 5f;
    /* Player's jump height */
    [SerializeField]
    [Range(10f, 50f)]
    private float m_JumpHeight = 5f;

    /* Player is grounded or not */
    private bool m_OnGround = true;

    /* Horizontal angle to calculate player's direction */
    private float m_YawAngle = 0f;
    /* Player's direction */
    private Vector3 m_Direction = Vector3.zero;
    public Vector3 GetDir()
    {
        return m_Direction;
    }

    /* Player's rigidbody */
    private Rigidbody m_Body;

    /* Camera */
    private CameraController m_CameraController;

    private bool m_IsFootstepPlaying = false;

    private Cane m_Cane;
    private bool m_IsCaneColliding = false;

    private Scanner m_Scanner;
    [Header("Footsteps Scanner Settings")]
    [SerializeField]
    private ushort m_NumberWaves = 1;
    [SerializeField]
    private ParticleSystem.MinMaxCurve m_AnimationCurve;
    [SerializeField]
    [Range(0f, 1f)]
    private float m_WaveSpeed = 1f;
    [SerializeField]
    private float m_Lifetime = 1f;
    [SerializeField]
    private float m_Scale = 10f;

    // Start is called before the first frame update
    void Start()
    {
        /* Fecthing components */
        m_Body = GetComponent<Rigidbody>();
        m_CameraController = FindObjectOfType<CameraController>();
        m_Cane = FindObjectOfType<Cane>();
        m_Scanner = GetComponent<Scanner>();

        /* Setting scanner parameters */
        m_Scanner.Size = m_Scale;
        m_Scanner.LifeTime = m_Lifetime;
        m_Scanner.Speed = m_WaveSpeed;
        m_Scanner.AnimationCurve = m_AnimationCurve;
    }

    private void OnCollisionEnter(Collision collision)
    {
        /* Grounds the player if the collision was on its feet */
        float epsilon = transform.localScale.y / 2;
        if (transform.position.y >= collision.GetContact(0).point.y - epsilon &&
            transform.position.y <= collision.GetContact(0).point.y + epsilon)
            m_OnGround = true;
    }

    //Coroutine footsteps
    private IEnumerator Footsteps()
    {
        if (m_IsFootstepPlaying)
            yield break;

        m_IsFootstepPlaying = true;

        Transform myTransform = transform;
        myTransform.position = transform.position - Vector3.down;

        if (m_NumberWaves == 1)
            m_Scanner.CreateScanner(myTransform);
        else if (m_NumberWaves > 1)
            StartCoroutine(m_Scanner.CreateMultipleScanner(myTransform, m_NumberWaves));
            

        yield return new WaitForSeconds(1);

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

            if (Input.GetAxis("VerticalControllerL") != 0)
                movement += m_Direction * m_Speed * Input.GetAxis("VerticalControllerL");
            if (Input.GetAxis("HorizontalControllerL") != 0)
                movement += Vector3.Cross(m_Direction, Vector3.up) * m_Speed * Input.GetAxis("HorizontalControllerL");
        }

        if (Input.GetKey(KeyCode.S))
            movement -= m_Direction * m_Speed;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S) ||
            Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D) ||
            Input.GetAxis("VerticalControllerL") != 0 || Input.GetAxis("HorizontalControllerL") != 0)
        {
            StartCoroutine(Footsteps());
        }

        /* Jump */
        if (Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.Space) && m_OnGround)
        {
            m_Body.AddForce(transform.up * m_JumpHeight, ForceMode.Impulse);
            m_OnGround = false;
        }

        //////////

        /* Moves the player */
        transform.Translate(movement * Time.deltaTime);
        
    }
}
