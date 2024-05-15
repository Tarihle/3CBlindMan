using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wave : MonoBehaviour
{
    [SerializeField]
    [Range(1f, 10f)]
    private float m_WaveSpeed = 1f;
    [SerializeField]
    [Range(1f, 100f)]
    private float m_WaveRange = 50f;
    [SerializeField]
    [Range(5f, 20f)]
    private float m_WaveIntensity = 5f;

    private Vector3 m_Up;

    private Light m_SpotLight;

    // Start is called before the first frame update
    void Start()
    {
        m_Up = new Vector3(0f, m_WaveSpeed * Time.deltaTime, 0f);
        m_SpotLight = GetComponentInChildren<Light>();

        m_SpotLight.range = m_WaveRange;
        m_SpotLight.intensity = m_WaveIntensity;
    }

    public void SetWaveRange(float range)
    {
        m_WaveRange = range;
        m_SpotLight.range = m_WaveRange;
    }

    public void SetWaveIntensity(float intensity)
    {
        m_WaveIntensity = intensity;
        m_SpotLight.intensity = m_WaveIntensity;
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.y == 1000)
            return;
        else if (transform.position.y > m_WaveRange)
        {
            transform.position = new Vector3(transform.position.x, 1000, transform.position.z);
            return;
        }

        transform.Translate(m_Up);
    }
}
