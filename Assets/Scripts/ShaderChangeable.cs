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
    private float m_FadingTime = 1f;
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
        m_CurrentMat = "base";
    }

    public void ChangetoBase()
    {

        GetComponent<Renderer>().material = m_BaseMat;

        m_CurrentMat = "Base";
        m_LockShader = false;

        OnChangetoBase.Invoke();
    }

    public void ChangetoWireframe()
    {
        if (m_LockShader)
            return;

        m_Accumulator = 1f;

        GetComponent<Renderer>().material = m_WireframeMat;
        GetComponent<Renderer>().material.SetColor("_WireframeFrontColour", m_WireframeColor);
        GetComponent<Renderer>().material.SetColor("_WireframeBackColour", m_WireframeColor);

        m_CurrentMat = "Wireframe";

        OnChangetoWireframe.Invoke();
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
            m_Accumulator -= Time.deltaTime / m_FadingTime;

        if (m_CurrentMat == "Wireframe")
        {
            //Color newColor = Vector4.Lerp(Color.black, Color.red, m_Accumulator);

            GetComponent<Renderer>().material.SetColor("_WireframeFrontColour", Vector4.Lerp(Color.black, m_WireframeColor, m_Accumulator));
            GetComponent<Renderer>().material.SetColor("_WireframeBackColour", Vector4.Lerp(Color.black, m_WireframeColor, m_Accumulator));
        }

    }
}
