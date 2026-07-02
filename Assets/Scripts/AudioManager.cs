using System.Threading;
using Cysharp.Threading.Tasks;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    public EventInstance musicEventInstance;
    public EventInstance ambienceEventInstance;

    [Header("Music")]
    public EventReference titleScreenMusic;
    public EventReference gameplayMusic;

    [Header("SFX")]
    public EventReference uiClickSound;
    public EventReference uiHoverSound;
    public EventReference doorSound;
    public EventReference buttonClickSound;
    public EventReference walkSound;
    public EventReference leverSound;

    [Header("Ambience")]
    public EventReference ambientNoise;

    [Header("Volume")]
    [Range(0, 1)] public float masterVolume { get; set; }
    [Range(0, 1)] public float sfxVolume { get; set; }
    [Range(0, 1)] public float musicVolume { get; set; }
    [Range(0, 1)] public float ambienceVolume { get; set; }

    private Bus masterBus;
    private Bus musicBus;
    private Bus sfxBus;
    private Bus ambienceBus;

    public bool areBussesInitialized = false;
    private bool isMusicPlaying = false;
    private bool isAmbiencePlaying = false;

    private const float DEFAULT_VOLUME = 0.5f;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(this);
        else Instance = this;

        DontDestroyOnLoad(gameObject);

        LoadBusses(this.GetCancellationTokenOnDestroy()).Forget();
    }

    void Update()
    {
        if (areBussesInitialized)
        {
            masterBus.setVolume(masterVolume);
            sfxBus.setVolume(sfxVolume);
            musicBus.setVolume(musicVolume);
            ambienceBus.setVolume(ambienceVolume);
        }
    }

    public async UniTask LoadBusses(CancellationToken ct = default)
    {
        await UniTask.WaitUntil(() => !RuntimeManager.HaveAllBanksLoaded, cancellationToken: ct);

        masterBus = RuntimeManager.GetBus("bus:/");
        sfxBus = RuntimeManager.GetBus("bus:/SFX");
        musicBus = RuntimeManager.GetBus("bus:/Music");
        ambienceBus = RuntimeManager.GetBus("bus:/Ambience");

        if (!areBussesInitialized)
        {
            masterVolume = DEFAULT_VOLUME;
            sfxVolume = DEFAULT_VOLUME;
            musicVolume = DEFAULT_VOLUME;
            ambienceVolume = DEFAULT_VOLUME;
        }

        masterBus.setVolume(masterVolume);
        sfxBus.setVolume(sfxVolume);
        musicBus.setVolume(musicVolume);
        ambienceBus.setVolume(ambienceVolume);

        areBussesInitialized = true;
    }

    public void PlayOneShot(EventReference sound)
    {
        RuntimeManager.PlayOneShot(sound);
    }

    public EventInstance CreateEventInstance(EventReference eventReference)
    {
        EventInstance newInstance = RuntimeManager.CreateInstance(eventReference);
        Debug.Log(newInstance);
        return newInstance;
    }

    public void StopMusic()
    {
        musicEventInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        isMusicPlaying = false;
    }

    public void StopAmbience()
    {
        ambienceEventInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        isAmbiencePlaying = false;
    }

    public void PauseUnpause()
    {
        musicEventInstance.getPaused(out bool isMusicPaused);
        musicEventInstance.setPaused(!isMusicPaused);
        ambienceEventInstance.getPaused(out bool isAmbiencePaused);
        ambienceEventInstance.setPaused(!isAmbiencePaused);
    }

    public async UniTask InitializeMusic(EventReference music, CancellationToken ct = default)
    {
        await UniTask.WaitUntil(() => areBussesInitialized, cancellationToken: ct);

        if (isMusicPlaying) StopMusic();
        musicEventInstance = CreateEventInstance(music);
        musicEventInstance.start();
        isMusicPlaying = true;
    }

    public async UniTask InitializeAmbience(EventReference ambience, CancellationToken ct = default)
    {
        await UniTask.WaitUntil(() => areBussesInitialized, cancellationToken: ct);

        if (isAmbiencePlaying) StopAmbience();
        ambienceEventInstance = CreateEventInstance(ambience);
        ambienceEventInstance.start();
        isAmbiencePlaying = true;
    }
}
