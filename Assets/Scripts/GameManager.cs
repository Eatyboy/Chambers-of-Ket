using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(this);
        else Instance = this;

        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Start()
    {
        StartCoroutine(AudioManager.Instance.InitializeMusic(AudioManager.Instance.gameplayMusic));
        StartCoroutine(AudioManager.Instance.InitializeAmbience(AudioManager.Instance.ambientNoise));
    }
}
