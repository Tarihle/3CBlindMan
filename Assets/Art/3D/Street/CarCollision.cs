using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

public class CarCollision : MonoBehaviour
{
    private bool collisionHandled = false;
    private Player m_Player;

    [Header("Events")]
    public UnityEvent OnCollision;

    private void Start()
    {
        m_Player = FindObjectOfType<Player>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Check if the object collided with is the player and if the collision has been handled already
        if (collision.gameObject.CompareTag("Player") && !collisionHandled)
        {
            Debug.Log("Died by Prius");

            // Set the collisionHandled flag to true to prevent multiple collision triggers
            collisionHandled = true;
            OnCollision.Invoke();

            // Play both audio sources
            //TrafficSound1.Play();

            StartCoroutine(FadeOut());

            //GameObject.FindWithTag("TrafficAudio").GetComponent<AudioSource>().Stop();
            m_Player.MovementEnabler = false;

            collision.gameObject.GetComponent<Rigidbody>().isKinematic = true;

            FadeOutScript.Instance.PlayFadeOut();
        }
    }

    private IEnumerator FadeOut()
    {
        yield return new WaitForSeconds(3);

        // Reload the current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
