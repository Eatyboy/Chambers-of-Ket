using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreen : MonoBehaviour
{
    [SerializeField] private GameObject creditsPanel;

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.None;
        CloseCredits();

        StartCoroutine(StartTitleScreenMusic());
    }

    private IEnumerator StartTitleScreenMusic()
    {
        yield return new WaitForEndOfFrame();
        StartCoroutine(AudioManager.Instance.InitializeMusic(AudioManager.Instance.titleScreenMusic));
    }

    public void StartGame()
    {
        AudioManager.Instance.StopMusic();
        SceneManager.LoadScene(1);
    }

    public void OpenCredits()
    {
        creditsPanel.SetActive(true);
    }

    public void CloseCredits()
    {
        creditsPanel.SetActive(false);
    }

    public void ExitGame()
    {
        AudioManager.Instance.StopMusic();
        Application.Quit();
    }
}
