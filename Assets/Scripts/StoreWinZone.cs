using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class StoreWinZone : MonoBehaviour
{
    [SerializeField] string m_sceneName;
    [SerializeField] GameObject m_objectToWin;

    [Header("Events")]
    [SerializeField] UnityEvent m_onWin;

    private void Awake() => m_onWin.AddListener(delegate{SceneManager.LoadScene(m_sceneName);});
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == m_objectToWin) m_onWin.Invoke();
    }
}
