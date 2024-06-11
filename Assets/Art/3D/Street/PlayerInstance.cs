using UnityEngine;

public class PlayerInstance : MonoBehaviour
{
    [HideInInspector]
    public static PlayerInstance Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }
}
