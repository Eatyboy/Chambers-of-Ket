using Cysharp.Threading.Tasks;
using FMODUnity;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

public readonly struct SceneNames
{
    public const string bootstrap = "Bootstrap";
    public const string titleScreen = "Title Screen";
    public const string game = "Game";
}

public struct SceneData
{
    public string name;
    public EventReference? music;
    public EventReference? ambience;
}

public readonly struct Scenes
{
    public static readonly SceneData bootstrap = new()
    {
        name = SceneNames.bootstrap,
        music = null,
        ambience = null,
    };
    public static readonly SceneData game = new()
    {
        name = SceneNames.game,
        music = AudioManager.Instance.gameplayMusic,
        ambience = AudioManager.Instance.ambientNoise,
    };
    public static readonly SceneData titleScreen = new()
    {
        name = SceneNames.titleScreen,
        music = AudioManager.Instance.titleScreenMusic,
        ambience = null,
    };

    public static readonly Dictionary<string, SceneData> sceneMap = new()
    {
        [SceneNames.bootstrap] = bootstrap,
        [SceneNames.game] = game,
        [SceneNames.titleScreen] = titleScreen,
    };
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private const float fadeDuration = 0.5f;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(this);
        else Instance = this;

        DontDestroyOnLoad(gameObject);

        Cursor.lockState = CursorLockMode.Locked;
    }

    public static async UniTask ChangeScenes(SceneData scene, CancellationToken ct = default)
    {
        AudioManager.Instance.StopMusic();
        AudioManager.Instance.StopAmbience();
        await ScreenFader.FadeOut(fadeDuration, ct);

        await SceneManager.LoadSceneAsync(scene.name);
        var postLoadCt = Instance.GetCancellationTokenOnDestroy();

        var audioTasks = new List<UniTask>();
        if (scene.music.HasValue)
            audioTasks.Add(AudioManager.Instance.InitializeMusic(scene.music.Value, postLoadCt));
        if (scene.ambience.HasValue)
            audioTasks.Add(AudioManager.Instance.InitializeAmbience(scene.ambience.Value, postLoadCt));
        await UniTask.WhenAll(audioTasks);
        await ScreenFader.FadeIn(fadeDuration, postLoadCt);
    }
}
