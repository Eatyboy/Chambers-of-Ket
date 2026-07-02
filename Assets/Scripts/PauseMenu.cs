using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private Animator[] buttons;

    public static PauseMenu Instance;

    public bool paused = false;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(this);
        else Instance = this;
    }

    private void Start()
    {
        UnpauseGame();
    }

    public void PauseGame()
    {
        Time.timeScale = 0;

        Cursor.lockState = CursorLockMode.None;
        AudioManager.Instance.PauseUnpause();

        pauseMenu.SetActive(true);

        foreach (var button in buttons)
        {
            button.ResetTrigger("Highlighted");
            button.ResetTrigger("Pressed");
            button.Play("Normal", 0, 0.0f);
            button.transform.localScale = Vector3.one;
        }

        paused = true;
    }

    public void UnpauseGame()
    {
        Time.timeScale = 1;

        Cursor.lockState = CursorLockMode.Locked;
        AudioManager.Instance.PauseUnpause();

        foreach (var button in buttons)
        {
            button.ResetTrigger("Highlighted");
            button.ResetTrigger("Pressed");
            button.Play("Normal", 0, 0.0f);
            button.transform.localScale = Vector3.one;
        }

        pauseMenu.SetActive(false);

        paused = false;
    }

    public void ExitToTitle()
    {
        GameManager.ChangeScenes(Scenes.titleScreen).Forget();
    }
}
