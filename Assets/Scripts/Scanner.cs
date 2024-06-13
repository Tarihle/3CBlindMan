using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class Scanner : MonoBehaviour
{
    [SerializeField]
    [Tooltip("Scanner prefab object")]
    private GameObject m_ScannerPrefab;     /* Scanner prefab object */

    private MinMaxCurve m_AnimationCurve;   /* Animation curve of the particle */

    /// <summary>AnimationCurve getter/setter.</summary>
    public MinMaxCurve AnimationCurve
    {
        get => m_AnimationCurve;
        set
        {
            m_AnimationCurve = value;
        }
    }

    private float m_Speed = 1f;             /* Particle's growth speed */

    /// <summary>Speed getter/setter.</summary>
    public float Speed
    {
        get => m_Speed;
        set
        {
            m_Speed = value;
        }
    }

    private float m_LifeTime = 1f;          /* Patricle's lifetime (in seconds) */

    /// <summary>Lifetime getter/setter.</summary>
    public float LifeTime
    {
        get => m_LifeTime;
        set
        {
            m_LifeTime = value;
        }
    }

    private float m_Size = 20f;             /* Particle's final size */

    /// <summary>Size getter/setter.</summary>
    public float Size
    {
        get => m_Size;
        set
        {
            m_Size = value;
        }
    }

    private Color m_Color = Color.white;    /* Patricle's color */

    /// <summary>Color getter/setter.</summary>
    public Color Color
    {
        get => m_Color;
        set
        {
            m_Color = value;
        }
    }

    /// <summary>Creates a particle that will grow with time.</summary>
    public void CreateScanner(Vector3 position)
    {
        /* Creating a new instance of the given scanner prefab object */
        GameObject scanner = Instantiate(m_ScannerPrefab, position, Quaternion.identity);
        ParticleSystem scannerParticleSystem = scanner.transform.GetChild(0).GetComponent<ParticleSystem>();

        if (scannerParticleSystem == null ) 
        {
            Debug.LogError("No particle system available");
            return;
        }

        /* Setting particle system parameters */
        var mainSettings = scannerParticleSystem.main;
        mainSettings.startLifetime = m_LifeTime;
        mainSettings.startSize = m_Size;
        mainSettings.simulationSpeed = m_Speed;
        mainSettings.startColor = m_Color;

        var sizeLifetime = scannerParticleSystem.sizeOverLifetime;
        sizeLifetime.size = m_AnimationCurve;

        /* Destroying the instance at the end of its life */
        Destroy(scanner, m_LifeTime + 1);
    }

    /// <summary>Creates multiple particles every quarter of a second.</summary>
    public IEnumerator CreateMultipleScanner(Vector3 position, ushort numberWaves)
    {
        for (int i = 0; i < numberWaves; i++) 
        {
            CreateScanner(position);
            yield return new WaitForSeconds(0.25f);
        }
    }

    /// <summary>Creates multiple particles with fixed parameters.</summary>
    public IEnumerator CreateMultipleScannerParameterized(Vector3 position, ushort numberWaves, float size, float lifeTime, float simulationSpeed)
    {
        for (int i = 0; i < numberWaves; i++)
        {
            /* Creating a new instance of the given scanner prefab object */
            GameObject scanner = Instantiate(m_ScannerPrefab, position, Quaternion.identity);
            ParticleSystem scannerParticleSystem = scanner.transform.GetChild(0).GetComponent<ParticleSystem>();

            if (scannerParticleSystem == null)
            {
                Debug.LogError("No particle system available");
                yield break;
            }

            /* Setting particle system parameters */
            var mainSettings = scannerParticleSystem.main;
            mainSettings.startLifetime = lifeTime;
            mainSettings.startSize = size;
            mainSettings.simulationSpeed = simulationSpeed;
            mainSettings.startColor = m_Color;

            var sizeLifetime = scannerParticleSystem.sizeOverLifetime;
            sizeLifetime.size = m_AnimationCurve;

            /* Destroying the instance at the end of its life */
            Destroy(scanner, lifeTime + 1);
            yield return new WaitForSeconds(0.25f);
        }
    }
}
