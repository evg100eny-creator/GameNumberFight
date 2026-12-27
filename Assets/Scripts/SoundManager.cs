using UnityEngine;
using UnityEngine.SceneManagement;

public class SoundManager : MonoBehaviour
{
    public GameObject soundOnButton;
    public GameObject soundOffButton;

    private void Start()
    {
        bool isSoundOn = PlayerPrefs.GetInt("isSoundOn", 1) == 1;
        UpdateSoundButtons(isSoundOn);
        ToggleAllAudioSources(!isSoundOn);
    }

    public void ToggleSound()
    {
        bool isSoundOn = PlayerPrefs.GetInt("isSoundOn", 1) == 1;
        isSoundOn = !isSoundOn;

        AudioManager.Instance.MuteMusic(!isSoundOn);
        ToggleAllAudioSources(!isSoundOn);
        UpdateSoundButtons(isSoundOn);

        if (isSoundOn)
        {
            AudioManager.Instance.PlayMusic();
        }

        PlayerPrefs.SetInt("isSoundOn", isSoundOn ? 1 : 0);
    }

    private void UpdateSoundButtons(bool isSoundOn)
    {
        soundOnButton.SetActive(isSoundOn);
        soundOffButton.SetActive(!isSoundOn);
    }

    private void ToggleAllAudioSources(bool mute)
    {
        AudioSource[] audioSources = FindObjectsOfType<AudioSource>();
        foreach (AudioSource audioSource in audioSources)
        {
            audioSource.mute = mute;
        }
    }
}
