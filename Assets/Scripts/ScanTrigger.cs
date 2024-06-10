using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScanTrigger : MonoBehaviour
{
    private ParticleSystem m_ParentPS;
    private ParticleSystem.Particle[] m_Particles;

    // Start is called before the first frame update
    void Start()
    {
        m_ParentPS = GetComponentInParent<ParticleSystem>();
        m_Particles = new ParticleSystem.Particle[1];
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == 8 && (other.gameObject.CompareTag("ShaderChangeable") || other.gameObject.CompareTag("Grabbable")))
            StartCoroutine(other.gameObject.GetComponent<ShaderChangeable>().ChangetoWireframe());
    }

    // Update is called once per frame
    void Update()
    {
        //float size = ParticleSystem.Particle.GetCurrentSize(m_ParentPS);
        //float size = m_Particle.GetCurrentSize(m_ParentPS);
        var count = m_ParentPS.GetParticles(m_Particles);

        Vector3 size;

        if (count > 0)
        {
            size = m_Particles[0].GetCurrentSize3D(m_ParentPS);
            transform.localScale = size;
        }
    }
}
