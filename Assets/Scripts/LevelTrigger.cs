using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class LevelTrigger : MonoBehaviour
{
    public enum TriggerType
    {
        ByPlayer,
        ByObject
    } 

    [Header("Scene Switching")]
    [SerializeField] string m_sceneToLoad;

    [Header("Activation")]
    [SerializeField] bool m_TriggerOnce;
    private bool m_Triggered = false;
    [SerializeField] TriggerType m_TriggerBy;
    [SerializeField] GameObject m_Object;


    [Header("Events")]
    [SerializeField] UnityEvent m_OnTrigger;

    private Gamepad m_Controller;

    void Start()
    {
        m_Controller = Singleton<ControllerManager>.Instance.UsedController;
    }

    private void Update()
    {
        m_Controller = Gamepad.current;

        if (m_Controller != null)
        {
            // Switch to the next scene
            if (m_Controller.dpad.right.wasPressedThisFrame || m_Controller.dpad.up.wasPressedThisFrame)
            {
                SwitchToNextScene();
            }

            // Switch to the previous scene
            if (m_Controller.dpad.left.wasPressedThisFrame || m_Controller.dpad.down.wasPressedThisFrame)
            {
                SwitchToPreviousScene();
            }
        }

        if (Keyboard.current.iKey.wasPressedThisFrame)
        {
            SwitchToNextScene();
        }
        if (Keyboard.current.uKey.wasPressedThisFrame)
        {
            SwitchToPreviousScene();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (m_Triggered) return;

        if ((m_TriggerBy is TriggerType.ByObject && other.gameObject == m_Object) || (m_TriggerBy is TriggerType.ByPlayer && other.gameObject.layer == 3)) 
        {
            m_OnTrigger.Invoke();
            if (m_TriggerOnce) m_Triggered = true;
        }
    }

    public void ChangeScene()
    {
        SceneManager.LoadScene(m_sceneToLoad);
    }

    private void SwitchToNextScene()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = (currentSceneIndex + 1) % SceneManager.sceneCountInBuildSettings;
        SceneManager.LoadScene(nextSceneIndex);
    }

    private void SwitchToPreviousScene()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int previousSceneIndex = (currentSceneIndex - 1 + SceneManager.sceneCountInBuildSettings) % SceneManager.sceneCountInBuildSettings;
        SceneManager.LoadScene(previousSceneIndex);
    }
}
