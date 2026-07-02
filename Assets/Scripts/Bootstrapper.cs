using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Bootstrapper : MonoBehaviour
{
    private static bool isInitialized;

    private void Awake()
    {
        if (isInitialized)
        {
            Destroy(gameObject);
            return;
        }

        isInitialized = true;
        //DontDestroyOnLoad(gameObject);
        Application.runInBackground = true;

        //SaveSystem.Initialize();
    }

    private void Start()
    {
        if (SceneManager.loadedSceneCount == 1)
        {
            SceneManager.LoadScene(SceneNames.titleScreen, LoadSceneMode.Additive);
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
#if UNITY_EDITOR
        Scene currentlyLoadedEditorScene = SceneManager.GetActiveScene();
#endif

        if (!SceneManager.GetSceneByName(SceneNames.bootstrap).isLoaded)
            SceneManager.LoadScene(SceneNames.bootstrap, LoadSceneMode.Single);

#if UNITY_EDITOR
        if (currentlyLoadedEditorScene.IsValid())
        {
            SceneManager.LoadSceneAsync(currentlyLoadedEditorScene.name, LoadSceneMode.Additive);
        }
#endif
    }
}
