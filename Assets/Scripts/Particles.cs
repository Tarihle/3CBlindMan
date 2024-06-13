using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Particles : MonoBehaviour
{
    [Header("Object Settings")]
    [SerializeField]
    [Tooltip ("Size of the Particle Sytem object/How far away will the particle be generated")]
    private Vector3 m_Scale = Vector3.one;  /* Size of the Particle Sytem object/How far away will the particle be generated */
    [SerializeField]
    [Tooltip("Distance from the Particle System to render the particles")]
    private float m_Distance = 1f;          /* Distance from the Particle System to render the particles */

    [Header("Particles Settings")]
    [SerializeField]
    [Tooltip("Color of the particles")]
    private Color m_Color = Color.white;    /* Color of the particles */
    [SerializeField]
    [Range(0f, 0.2f)]
    [Tooltip("Size of individual particles")]
    private float m_ParticleSize = 0.05f;   /* Size of individual particles */

    private ParticleSystem m_ParticleSystem;/* Particle System */
    private SphereCollider m_RenderSphere;  /* Sphere of radius m_Distance where the particles are rendered */


    // Start is called before the first frame update
    void Start()
    {
        /* Fetching components */
        m_RenderSphere = GetComponent<SphereCollider>();
        m_ParticleSystem = GetComponentInChildren<ParticleSystem>();

        /* Setting variables */
        m_RenderSphere.radius = m_Distance;

        var SystemShape = m_ParticleSystem.shape;
        SystemShape.scale = m_Scale;

        var SystemMain = m_ParticleSystem.main;
        SystemMain.startColor = m_Color;
        SystemMain.startSize = m_ParticleSize;
    }

    private void OnTriggerEnter(Collider other)
    {
        /* Enabling the particles when the player is in the render sphere */
        if (!other.gameObject.CompareTag("Player"))
            return;

        var SystemEmissions = m_ParticleSystem.emission;
        SystemEmissions.enabled = true;
    }

    private void OnTriggerExit(Collider other)
    {
        /* Disabling the particles when the player out of the render sphere */
        if (!other.gameObject.CompareTag("Player"))
            return;

        var SystemEmissions = m_ParticleSystem.emission;
        SystemEmissions.enabled = false;
    }
}
