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
        E_STANDARDRANDOM,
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
        /* We need an AudioSource to play sounds, so we add one */
        m_MainSource = gameObject.AddComponent<AudioSource>();

        /* Setting volume */
        m_MainSource.volume = m_Volume;
    }

    /// <summary>Plays a sound depending on the chosen play mode.</summary>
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
            case PLAYMODE.E_STANDARDRANDOM:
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

    /// <summary>Plays the first clip in the container.</summary>
    private void PlaySolo()
    {
        if (m_AudioClips == null)
            return;

        m_MainSource.clip = m_AudioClips[0];
        m_MainSource.Play();
    }

    /// <summary>Plays a random clip in the container without removing it from the queue.</summary>
    private void PlayRandomStandard()
    {
        if (m_AudioClips == null)
            return;
        int rand = RandomNumberGenerator.GetInt32(m_AudioClips.Length - 1);
        m_MainSource.clip = m_AudioClips[rand];
        m_MainSource.Play();
    }
}
