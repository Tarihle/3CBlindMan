using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundEmittingObject : MonoBehaviour
{
    private Scanner m_Scanner;
    [Header("Scanner Emission Settings")]
    [SerializeField]
    [Tooltip("Color of the wave")]
    private Color m_Color = Color.white;
    [SerializeField]
    [Tooltip("Number of waves to generate for each 'pulse'")]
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
    [SerializeField]
    [Tooltip("Defines if object need to emits from its creation")]
    private bool m_PlayFromStart = false;
    [SerializeField]
    [Tooltip("Defines if object emission should loop")]
    private bool m_Loop = false;
    [SerializeField]
    [Range (0f, 10f)]
    [Tooltip("Time between each possible emission (in seconds)")]
    private float m_DeltaPlay = 1f;

    private bool m_IsPlaying = false;
    private bool m_ShouldPlay = false;
    // m_ShouldPlay getter/setter
    public bool EmitterEnabler
    {
        get { return m_ShouldPlay; }

        set {
            if (!m_PlayFromStart)
                m_ShouldPlay = value;
            }
    }

    ////////////////////////////////////////////////////////////

    // Start is called before the first frame update
    void Start()
    {
        m_Scanner = GetComponent<Scanner>();

        /* Setting scanner parameters */
        m_Scanner.Size = m_Scale;
        m_Scanner.LifeTime = m_Lifetime;
        m_Scanner.Speed = m_WaveSpeed;
        m_Scanner.AnimationCurve = m_AnimationCurve;
        m_Scanner.Color = m_Color;

        if (m_PlayFromStart)
            m_ShouldPlay = true;
    }

    IEnumerator BeginEmission()
    {
        if (m_IsPlaying)
            yield break;

        m_IsPlaying = true;

        Vector3 wavePosition = transform.position + Vector3.down;

        if (m_NumberWaves == 1)
            m_Scanner.CreateScanner(wavePosition);
        else if (m_NumberWaves > 1)
            StartCoroutine(m_Scanner.CreateMultipleScanner(wavePosition, m_NumberWaves));

        yield return new WaitForSeconds(m_DeltaPlay);

        m_IsPlaying = false;

    }

    // Update is called once per frame
    void Update()
    {
        if (m_Loop && !m_IsPlaying && m_ShouldPlay)
        {
            StartCoroutine(BeginEmission());
        }
    }
}
