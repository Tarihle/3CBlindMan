using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class CarCollision : MonoBehaviour
{
    [SerializeField] AudioSource TrafficSound1;

    private bool collisionHandled = false;

    private void OnCollisionEnter(Collision collision)
    {
        // Check if the object collided with is the player and if the collision has been handled already
        if (collision.gameObject.CompareTag("Player") && !collisionHandled)
        {
            // Set the collisionHandled flag to true to prevent multiple collision triggers
            collisionHandled = true;

            // Play both audio sources
            TrafficSound1.Play();

            StartCoroutine(FadeOut());

            GameObject.FindWithTag("TrafficAudio").GetComponent<AudioSource>().Stop();
            // Player.canMove = false;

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
