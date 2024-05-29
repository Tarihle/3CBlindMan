using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShaderChangeable : MonoBehaviour
{
    [SerializeField]
    private Material m_BaseMat;
    [SerializeField]
    private Material m_WireframeMat;
    [SerializeField]
    private Material m_FresnelMat;

    private string m_CurrentMat;

    private float m_Accumulator;

    // Start is called before the first frame update
    void Start()
    {
        m_CurrentMat = "base";
    }
    
    public void ChangetoWireframe()
    {
        m_Accumulator = 1f;

        GetComponent<Renderer>().material = m_WireframeMat;
        GetComponent<Renderer>().material.SetColor("_WireframeFrontColour", Color.red);
        GetComponent<Renderer>().material.SetColor("_WireframeBackColour", Color.red);

        m_CurrentMat = "Wireframe";
    }

    // Update is called once per frame
    void Update()
    {
        if (m_Accumulator > 0f)
            m_Accumulator -= Time.deltaTime;

        if (m_CurrentMat == "Wireframe")
        {
            //Color newColor = Vector4.Lerp(Color.black, Color.red, m_Accumulator);

            GetComponent<Renderer>().material.SetColor("_WireframeFrontColour", Vector4.Lerp(Color.black, Color.red, m_Accumulator));
            GetComponent<Renderer>().material.SetColor("_WireframeBackColour", Vector4.Lerp(Color.black, Color.red, m_Accumulator));
        }

    }
}
