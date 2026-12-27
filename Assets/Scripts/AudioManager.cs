using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            audioSource = GetComponent<AudioSource>();

            if (PlayerPrefs.HasKey("isSoundOn"))
            {
                bool isSoundOn = PlayerPrefs.GetInt("isSoundOn") == 1;
                audioSource.mute = !isSoundOn;
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayMusic()
    {
        if (!audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }

    public void PauseMusic()
    {
        audioSource.Pause();
    }

    public void ResumeMusic()
    {
        if (!audioSource.mute)
        {
            audioSource.UnPause();
        }
    }

    public void SetMusicTime(float time)
    {
        audioSource.time = time;
    }

    public float GetMusicTime()
    {
        return audioSource.time;
    }

    public void MuteMusic(bool mute)
    {
        audioSource.mute = mute;
        PlayerPrefs.SetInt("isSoundOn", mute ? 0 : 1);
    }
}
