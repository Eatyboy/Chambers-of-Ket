using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class VolumeSliders : MonoBehaviour
{
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider ambienceSlider;

    private void Awake()
    {
        StartCoroutine(InitSliders());
    }

    private IEnumerator InitSliders()
    {
        yield return new WaitUntil(() => AudioManager.Instance.areBussesInitialized);

        masterSlider.value = AudioManager.Instance.masterVolume;
        musicSlider.value = AudioManager.Instance.musicVolume;
        sfxSlider.value = AudioManager.Instance.sfxVolume;
        ambienceSlider.value = AudioManager.Instance.ambienceVolume;
    }

    public void UpdateMaster()
    {
        AudioManager.Instance.masterVolume = masterSlider.value;
    }

    public void UpdateMusic()
    {
        AudioManager.Instance.musicVolume = musicSlider.value;
    }

    public void UpdateSFX()
    {
        AudioManager.Instance.sfxVolume = sfxSlider.value;
    }

    public void UpdateAmbience()
    {
        AudioManager.Instance.ambienceVolume = ambienceSlider.value;
    }
}
