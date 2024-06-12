using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class SoundPlayer : MonoBehaviour
{
    public enum PLAYMODE
    {
        E_SOLO,
        E_LIST,
        E_STANDARD,
        E_SHUFFLE,
        E_AVOIDREPEATINGLAST
    }

    [Header("SFXs Container")]
    [SerializeField]
    private AudioClip[] m_AudioClips;

    [Header("SFXs PlayMode")]
    [SerializeField]
    private PLAYMODE m_RandomMode;

    private AudioSource m_MainSource;

    [Header("Volume")]
    [SerializeField]
    [Range(0f, 1f)]
    private float m_Volume = 1f;


    // Start is called before the first frame update
    void Start()
    {
        m_MainSource = gameObject.AddComponent<AudioSource>();
        m_MainSource.volume = m_Volume;
    }

    public void PlaySound()
    {
        switch (m_RandomMode)
        {
            case PLAYMODE.E_SOLO:
                PlaySolo();
                break;
            case PLAYMODE.E_LIST:
                //PlayList();
                break;
            case PLAYMODE.E_STANDARD:
                PlayRandomStandard();
                break;
            case PLAYMODE.E_SHUFFLE:
                //PlayRandomShuffle();
                break;
            case PLAYMODE.E_AVOIDREPEATINGLAST:
                //PlayRandomAvoid();
                break;
            default:
                break;
        }
    }

    void PlaySolo()
    {
        if (m_AudioClips == null)
            return;

        Debug.Log("Playing sound" + m_AudioClips[0].name);

        m_MainSource.clip = m_AudioClips[0];
        m_MainSource.Play();
    }

    void PlayRandomStandard()
    {
        if (m_AudioClips == null)
            return;
        int rand = RandomNumberGenerator.GetInt32(m_AudioClips.Length - 1);
        m_MainSource.clip = m_AudioClips[rand];
        m_MainSource.Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
