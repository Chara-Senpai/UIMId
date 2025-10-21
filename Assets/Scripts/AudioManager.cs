using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Mixer Reference")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Sliders")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("Sound Effect")]
    [SerializeField] private AudioClip buttonClickSound;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        LoadAndApplyVolumes();

        InitializeSliders();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        InitializeSliders();
        Attachbuttonsounds();
    }

    public void SetSliders(Slider master, Slider music, Slider sfx)
    {
    masterSlider = master;
    musicSlider = music;
    sfxSlider = sfx;
    InitializeSliders();
    }


    public void InitializeSliders()
    {
        float masterValue = PlayerPrefs.GetFloat("MasterVolume", 1f);
        float musicValue = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float sfxValue = PlayerPrefs.GetFloat("SFXVolume", 1f);

        if (masterSlider != null)
        {
            masterSlider.onValueChanged.RemoveAllListeners();
            masterSlider.value = masterValue;
            masterSlider.onValueChanged.AddListener(SetMasterVolume);
            SetMasterVolume(masterValue);
        }

        if (musicSlider != null)
        {
            musicSlider.onValueChanged.RemoveAllListeners();
            musicSlider.value = musicValue;
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
            SetMusicVolume(musicValue);
        }

        if (sfxSlider != null)
        {
            sfxSlider.onValueChanged.RemoveAllListeners();
            sfxSlider.value = sfxValue;
            sfxSlider.onValueChanged.AddListener(SetSFXVolume);
            SetSFXVolume(sfxValue);
        }
    }

    private void LoadAndApplyVolumes()
    {
        ApplyVolume("MasterVolume", PlayerPrefs.GetFloat("MasterVolume", 1f));
        ApplyVolume("MusicVolume", PlayerPrefs.GetFloat("MusicVolume", 1f));
        ApplyVolume("SFXVolume", PlayerPrefs.GetFloat("SFXVolume", 1f));

    }

    private void ApplyVolume(string parameter, float value)
    {
        float dB = Mathf.Lerp(-80f, 0f, Mathf.Clamp01(value));
        audioMixer.SetFloat(parameter, dB);
    }

    public void SetMasterVolume(float sliderValue)
{
    float inverted = 1f - sliderValue;
    ApplyVolume("MasterVolume", inverted);
    PlayerPrefs.SetFloat("MasterVolume", sliderValue);
}

public void SetMusicVolume(float sliderValue)
{
    float inverted = 1f - sliderValue;
    ApplyVolume("MusicVolume", inverted);
    PlayerPrefs.SetFloat("MusicVolume", sliderValue);
}

public void SetSFXVolume(float sliderValue)
{
    float inverted = 1f - sliderValue;
    ApplyVolume("SFXVolume", inverted);
    PlayerPrefs.SetFloat("SFXVolume", sliderValue);
}

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null)
            transform.Find("SFX").GetComponent<AudioSource>().PlayOneShot(clip);
    }

    public void Attachbuttonsounds()
    {
        Button[] buttons = FindObjectsOfType<Button>(true);

        foreach (Button btn in buttons)
        {
            btn.onClick.RemoveListener(() => PlaySFX(buttonClickSound));

            btn.onClick.AddListener(()=> PlaySFX(buttonClickSound));
        }
    }
}
