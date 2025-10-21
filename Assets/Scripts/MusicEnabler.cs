using UnityEngine;
using UnityEngine.UI;

public class MusicEnabler : MonoBehaviour
{
    public Slider masterSlider;
    public Slider musicSlider;
    public Slider sfxSlider;

    private void OnEnable()
    {
        if (AudioManager.Instance != null)
    {
    AudioManager.Instance.SetSliders(masterSlider, musicSlider, sfxSlider);
    }

    }

    private void FindSliders()
    {
        // Corrected order: FindObjectsInactive first, FindObjectsSortMode second
        Slider[] allSliders = GameObject.FindObjectsByType<Slider>(
            UnityEngine.FindObjectsInactive.Include,
            UnityEngine.FindObjectsSortMode.None
        );

        foreach (var s in allSliders)
        {
            switch (s.name)
            {
                case "MasterVol":
                    masterSlider = s;
                    break;
                case "MusicVol":
                    musicSlider = s;
                    break;
                case "SFXVol":
                    sfxSlider = s;
                    break;
            }
        }
    }

    private void InitializeSliders()
    {
        if (masterSlider != null)
        {
            float masterValue = PlayerPrefs.GetFloat("MasterVolume", 1f);
            masterSlider.value = masterValue;
            masterSlider.onValueChanged.RemoveAllListeners();
            masterSlider.onValueChanged.AddListener((v) => PlayerPrefs.SetFloat("MasterVolume", v));
        }

        if (musicSlider != null)
        {
            float musicValue = PlayerPrefs.GetFloat("MusicVolume", 1f);
            musicSlider.value = musicValue;
            musicSlider.onValueChanged.RemoveAllListeners();
            musicSlider.onValueChanged.AddListener((v) => PlayerPrefs.SetFloat("MusicVolume", v));
        }

        if (sfxSlider != null)
        {
            float sfxValue = PlayerPrefs.GetFloat("SFXVolume", 1f);
            sfxSlider.value = sfxValue;
            sfxSlider.onValueChanged.RemoveAllListeners();
            sfxSlider.onValueChanged.AddListener((v) => PlayerPrefs.SetFloat("SFXVolume", v));
        }
    }
}
