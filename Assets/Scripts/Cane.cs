using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Assertions;

public class Cane : MonoBehaviour
{
    /* Height where the character holds the cane (in meters) */
    [SerializeField]
    [Range(0.5f, 1.5f)]
    private float m_Height;

    /* Distance from the player, where the cane is touching the ground (in meters) */
    [SerializeField]
    [Range(0.5f, 1.5f)]
    private float m_Distance;

    /* Angle between the cane and the character (in degrees) */
    private float m_Angle = 0f;

    /* Size of the cane (in meters) */
    private float m_Size = 0f;

    private float m_Offset = 0f;

    [SerializeField]
    private GameObject m_Player;
    private CameraController m_Camera;
    
    private bool m_IsPlaying = false;

    private bool m_IsColliding = false;
    public bool GetIsColliding()
    {
        return m_IsColliding; 
    }

    // Start is called before the first frame update
    void Start()
    {
        Physics.IgnoreLayerCollision(3, 6);

        m_Camera = FindObjectOfType<CameraController>();

        m_Size = Mathf.Sqrt(m_Distance * m_Distance + m_Height * m_Height);
        m_Angle = Mathf.Asin(m_Distance / m_Size) * 180 / Mathf.PI;
        m_Offset = m_Player.transform.position.y - m_Size;

        transform.localPosition = new Vector3(0f, m_Height, 1f);
        transform.eulerAngles = new Vector3(-m_Angle, m_Camera.GetYaw(), 0f);
        transform.localScale = new Vector3(0.1f, m_Size, 0.1f);
    }

    private void CaneEchoLocation(float range = 10f, float intensity = 2.5f)
    {
        
    }

    private IEnumerator CaneSonar()
    {
        if (m_IsPlaying)
            yield break;

        m_IsPlaying = true;

        CaneEchoLocation();
        yield return new WaitForSeconds(0.25f);
        CaneEchoLocation();
        yield return new WaitForSeconds(0.25f);
        CaneEchoLocation();
        yield return new WaitForSeconds(1f);

        m_IsPlaying = false;

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == 8)
            m_IsColliding = true;
    }

    private void OnCollisionStay(Collision collision)
    {
        //if (collision.gameObject.layer == 7)
            //StartCoroutine(CaneSonar());
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.layer == 8)
            m_IsColliding = false;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = m_Player.transform.position - new Vector3(-0.15f, m_Offset, 0f) + m_Player.GetComponent<Player>().GetDir() * m_Size;
        transform.eulerAngles = new Vector3(-m_Angle, m_Camera.GetYaw(), -15f);
    }
}
