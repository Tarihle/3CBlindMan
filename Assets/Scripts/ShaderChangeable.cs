using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ShaderChangeable : MonoBehaviour
{
    [SerializeField]
    private Material m_BaseMat;
    [SerializeField]
    private Material m_WireframeMat;
    [SerializeField]
    private Material m_FresnelMat;

    // Start is called before the first frame update
    void Start()
    {

    }

    public void ChangeMat()
    {
        GetComponent<Renderer>().material = m_WireframeMat;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
