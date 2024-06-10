using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ShaderChangeable : MonoBehaviour
{
    [SerializeField]
    private Material m_BaseMat;
    [SerializeField]
    private Material m_WireframeMat;
    [SerializeField]
    private Material m_FresnelMat;
    [SerializeField]
    [Range(0.1f, 10f)]
    private float m_FadingInTime = 1f;
    [SerializeField]
    [Range(0.1f, 10f)]
    private float m_FadingOutTime = 1f;
    [SerializeField]
    private Color m_WireframeColor = Color.red;

    private string m_CurrentMat;

    private bool m_LockShader = false;

    private float m_Accumulator;

    ////////////////////////////////////////////////////////////

    [Header("Events")]
    public UnityEvent OnChangetoWireframe;
    public UnityEvent OnChangetoFresnel;
    public UnityEvent OnChangetoBase;

    // Start is called before the first frame update
    void Start()
    {
        m_CurrentMat = "Base";
    }

    public IEnumerator ChangetoBase()
    {
        if (m_CurrentMat == "Fresnel")
        {
            float fadeAcc = 0f;
            while (fadeAcc < 1f)
            {
                m_CurrentMat = "Base";

                if (m_CurrentMat != "Base")
                    yield break;

                fadeAcc += Time.deltaTime / m_FadingOutTime;

                GetComponent<Renderer>().material.SetColor("_FresnelColor",
                    Vector4.Lerp(Color.white, Color.black, fadeAcc));
                yield return null;
            }
        }
        else
        {
            m_CurrentMat = "Base";
        }

        GetComponent<Renderer>().material = m_BaseMat;

        m_LockShader = false;

        OnChangetoBase.Invoke();
    }

    public IEnumerator ChangetoWireframe()
    {
        if (m_LockShader)
            yield break;

        m_LockShader = true;
        m_CurrentMat = "Wireframe";

        GetComponent<Renderer>().material = m_WireframeMat;

        float fadeinAcc = 0f;

        while(fadeinAcc < 1f)
        {
            if (m_CurrentMat != "Wireframe")
                yield break;
            fadeinAcc += Time.deltaTime / m_FadingInTime;

            GetComponent<Renderer>().material.SetColor("_WireframeFrontColour", 
                Vector4.Lerp(GetComponent<Renderer>().material.GetColor("_WireframeFrontColour"), m_WireframeColor, fadeinAcc));
            GetComponent<Renderer>().material.SetColor("_WireframeBackColour", 
                Vector4.Lerp(GetComponent<Renderer>().material.GetColor("_WireframeFrontColour"), m_WireframeColor, fadeinAcc));
            yield return null;
        }

        m_Accumulator = 1f;
        OnChangetoWireframe.Invoke();
        m_LockShader = false;
    }

    public void ChangetoFresnel()
    {
        GetComponent<Renderer>().material = m_FresnelMat;

        m_CurrentMat = "Fresnel";
        m_LockShader = true;

        OnChangetoFresnel.Invoke();
    }

    // Update is called once per frame
    void Update()
    {
        if (m_Accumulator > 0f)
            m_Accumulator -= Time.deltaTime / m_FadingOutTime;

        if (m_CurrentMat == "Wireframe")
        {
            GetComponent<Renderer>().material.SetColor("_WireframeFrontColour", Vector4.Lerp(Color.black, m_WireframeColor, m_Accumulator));
            GetComponent<Renderer>().material.SetColor("_WireframeBackColour", Vector4.Lerp(Color.black, m_WireframeColor, m_Accumulator));
        }

    }
}
