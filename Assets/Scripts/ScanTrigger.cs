using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScanTrigger : MonoBehaviour
{
    private ParticleSystem m_ParentPS;              /* Parent's particle system */
    private ParticleSystem.Particle[] m_Particles;  /* Array of particles */

    // Start is called before the first frame update
    void Start()
    {
        /* Fetching/Creating needed components */
        m_ParentPS = GetComponentInParent<ParticleSystem>();
        m_Particles = new ParticleSystem.Particle[1];
    }

    private void OnTriggerEnter(Collider other)
    {
        /* Changing shader/material of wanted objects */
        if (other.gameObject.layer == 8 && (other.gameObject.CompareTag("ShaderChangeable") 
                                        || other.gameObject.CompareTag("Grabbable")))
            StartCoroutine(other.gameObject.GetComponent<ShaderChangeable>().ChangetoWireframe());
    }

    // Update is called once per frame
    void Update()
    {
        /* Getting number of particles in the system (and putting them in m_Particles) */
        var count = m_ParentPS.GetParticles(m_Particles);

        Vector3 size;

        /* Scaling trigger zone size to be the same size as the particle */
        if (count > 0)
        {
            size = m_Particles[0].GetCurrentSize3D(m_ParentPS);
            transform.localScale = size;
        }
    }
}
