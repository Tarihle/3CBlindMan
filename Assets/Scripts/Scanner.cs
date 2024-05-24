using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class Scanner : MonoBehaviour
{
    [SerializeField]
    private GameObject m_ScannerPrefab;

    private MinMaxCurve m_AnimationCurve;
    public MinMaxCurve AnimationCurve
    {
        get => m_AnimationCurve;
        set
        {
            m_AnimationCurve = value;
        }
    }

    private float m_Speed = 1f;
    public float Speed
    {
        get => m_Speed;
        set
        {
            m_Speed = value;
        }
    }

    private float m_LifeTime = 1f;
    public float LifeTime
    {
        get => m_LifeTime;
        set
        {
            m_LifeTime = value;
        }
    }

    private float m_Size = 20f;
    public float Size
    {
        get => m_Size;
        set
        {
            m_Size = value;
        }
    }

    private Color m_Color = Color.white;
    public Color Color
    {
        get => m_Color;
        set
        {
            m_Color = value;
        }
    }

    public void CreateScanner(Vector3 position)
    {
        GameObject scanner = Instantiate(m_ScannerPrefab, position, Quaternion.identity);
        ParticleSystem scannerParticleSystem = scanner.transform.GetChild(0).GetComponent<ParticleSystem>();

        if (scannerParticleSystem == null ) 
        {
            Debug.LogError("No particle system available");
            return;
        }

        var mainSettings = scannerParticleSystem.main;
        mainSettings.startLifetime = m_LifeTime;
        mainSettings.startSize = m_Size;
        mainSettings.simulationSpeed = m_Speed;
        mainSettings.startColor = m_Color;

        var sizeLifetime = scannerParticleSystem.sizeOverLifetime;
        sizeLifetime.size = m_AnimationCurve;

        Destroy(scanner, m_LifeTime + 1);
    }

    public IEnumerator CreateMultipleScanner(Vector3 position, ushort numberWaves)
    {
        for (int i = 0; i < numberWaves; i++) 
        {
            CreateScanner(position);
            yield return new WaitForSeconds(0.25f);
        }
    }

    public IEnumerator CreateMultipleScannerParameterized(Vector3 position, ushort numberWaves, float size, float lifeTime, float simulationSpeed)
    {
        for (int i = 0; i < numberWaves; i++)
        {
            GameObject scanner = Instantiate(m_ScannerPrefab, position, Quaternion.identity);
            ParticleSystem scannerParticleSystem = scanner.transform.GetChild(0).GetComponent<ParticleSystem>();

            if (scannerParticleSystem == null)
            {
                Debug.LogError("No particle system available");
                yield break;
            }

            var mainSettings = scannerParticleSystem.main;
            mainSettings.startLifetime = lifeTime;
            mainSettings.startSize = size;
            mainSettings.simulationSpeed = simulationSpeed;
            mainSettings.startColor = m_Color;

            var sizeLifetime = scannerParticleSystem.sizeOverLifetime;
            sizeLifetime.size = m_AnimationCurve;

            Destroy(scanner, lifeTime + 1);
            yield return new WaitForSeconds(0.25f);
        }
    }
}
