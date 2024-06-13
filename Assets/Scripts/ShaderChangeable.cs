using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ShaderChangeable : MonoBehaviour
{
    [SerializeField]
    [Tooltip("Base material")]
    private Material m_BaseMat;                 /* Base material */
    [SerializeField]
    [Tooltip("Wireframe material")]
    private Material m_WireframeMat;            /* Wireframe material */
    [SerializeField]
    [Tooltip("Fresnel material")]
    private Material m_FresnelMat;              /* Fresnel material */
    [SerializeField]
    [Range(0.1f, 10f)]
    [Tooltip("Material fade in time (in seconds)")]
    private float m_FadingInTime = 1f;          /* Material fade in time (in seconds) */
    [SerializeField]
    [Range(0.1f, 10f)]
    [Tooltip("Material fade out time (in seconds)")]
    private float m_FadingOutTime = 1f;         /* Material fade out time (in seconds) */
    [SerializeField]
    [Tooltip("Wireframe color")]
    private Color m_WireframeColor = Color.red; /* Wireframe color */

    ////////////////////////////////////////////////////////////

    private string m_CurrentMat;        /* Currently used material */    

    private bool m_LockShader = false;  /* Boolean to check if shader change is enabled */

    private float m_Accumulator;        /* Fade out lerp accumulator */

    ////////////////////////////////////////////////////////////

    [Header("Events")]
    public UnityEvent OnChangetoWireframe;
    public UnityEvent OnChangetoFresnel;
    public UnityEvent OnChangetoBase;

    // Start is called before the first frame update
    void Start()
    {
        /* Setting current material to base */
        m_CurrentMat = "Base";
    }

    /// <summary>Changing to base material coroutine.</summary>
    public IEnumerator ChangetoBase()
    {
        /* Transitioning between materials */
        if (m_CurrentMat == "Fresnel")
        {
            float fadeAcc = 0f;
            m_CurrentMat = "Base";

            while (fadeAcc < 1f)
            {

                /* Checking if material changed in between loop iterations */
                if (m_CurrentMat != "Base")
                    yield break;

                fadeAcc += Time.deltaTime / m_FadingOutTime;

                /* Fading color to black before setting new material */
                GetComponent<Renderer>().material.SetColor("_FresnelColor",
                    Vector4.Lerp(Color.white, Color.black, fadeAcc));
                yield return null;
            }
        }
        else
        {
            m_CurrentMat = "Base";
        }

        /* Setting material and enabling shader change */
        GetComponent<Renderer>().material = m_BaseMat;
        m_LockShader = false;

        /* Calling unity event */
        OnChangetoBase.Invoke();
    }

    /// <summary>Changing to wireframe material coroutine.</summary>
    public IEnumerator ChangetoWireframe()
    {
        if (m_LockShader)
            yield break;

        /* Setting material and disabling shader change */
        m_LockShader = true;
        m_CurrentMat = "Wireframe";
        GetComponent<Renderer>().material = m_WireframeMat;

        float fadeinAcc = 0f;

        while(fadeinAcc < 1f)
        {
            if (m_CurrentMat != "Wireframe")
                yield break;

            fadeinAcc += Time.deltaTime / m_FadingInTime;

            /* Fading in from black to color given in inspector */
            GetComponent<Renderer>().material.SetColor("_WireframeFrontColour", 
                Vector4.Lerp(GetComponent<Renderer>().material.GetColor("_WireframeFrontColour"), m_WireframeColor, fadeinAcc));
            GetComponent<Renderer>().material.SetColor("_WireframeBackColour", 
                Vector4.Lerp(GetComponent<Renderer>().material.GetColor("_WireframeFrontColour"), m_WireframeColor, fadeinAcc));
            yield return null;
        }

        /* Setting acc for fade out in update */
        m_Accumulator = 1f;
        m_LockShader = false;

        /* Calling unity event */
        OnChangetoWireframe.Invoke();
    }

    /// <summary>Changing to fresnel material coroutine.</summary>
    public void ChangetoFresnel()
    {
        /* Instant changing of material */
        GetComponent<Renderer>().material = m_FresnelMat;

        m_CurrentMat = "Fresnel";
        m_LockShader = true;

        /* Calling unity event */
        OnChangetoFresnel.Invoke();
    }

    // Update is called once per frame
    void Update()
    {
        if (m_Accumulator > 0f)
            m_Accumulator -= Time.deltaTime / m_FadingOutTime;

        /* Fading out wireframe color to black */
        if (m_CurrentMat == "Wireframe")
        {
            GetComponent<Renderer>().material.SetColor("_WireframeFrontColour", Vector4.Lerp(Color.black, m_WireframeColor, m_Accumulator));
            GetComponent<Renderer>().material.SetColor("_WireframeBackColour", Vector4.Lerp(Color.black, m_WireframeColor, m_Accumulator));
        }

    }
}
