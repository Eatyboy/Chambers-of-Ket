using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreen : MonoBehaviour
{
    [SerializeField] private GameObject creditsPanel;

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.None;
    }

    private void Start()
    {
        CloseCredits();
    }

    public void StartGame()
    {
        GameManager.ChangeScenes(Scenes.game).Forget();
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
