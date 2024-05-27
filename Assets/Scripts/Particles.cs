using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Particles : MonoBehaviour
{
    [Header("Object Settings")]
    [SerializeField]
    private Vector3 m_Scale = Vector3.one;
    [SerializeField]
    private float m_Distance = 1f;

    [Header("Particles Settings")]
    [SerializeField] 
    private Color m_Color = Color.white;
    [SerializeField]
    [Range(0f, 0.2f)]
    private float m_ParticleSize = 0.05f;

    private ParticleSystem m_ParticleSystem;
    private SphereCollider m_RenderSphere;


    // Start is called before the first frame update
    void Start()
    {
        m_RenderSphere = GetComponent<SphereCollider>();

        m_RenderSphere.radius = m_Distance;

        m_ParticleSystem = GetComponentInChildren<ParticleSystem>();

        var SystemShape = m_ParticleSystem.shape;
        SystemShape.scale = m_Scale;

        var SystemMain = m_ParticleSystem.main;
        SystemMain.startColor = m_Color;
        SystemMain.startSize = m_ParticleSize;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Player"))
            return;

        var SystemEmissions = m_ParticleSystem.emission;
        SystemEmissions.enabled = true;
        Debug.Log("Triggered");
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.gameObject.CompareTag("Player"))
            return;

        var SystemEmissions = m_ParticleSystem.emission;
        SystemEmissions.enabled = false;
        Debug.Log("Untriggered");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
