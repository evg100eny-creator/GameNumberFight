using UnityEngine;

public class SceneMusicManager : MonoBehaviour
{
    private void Start()
    {
        AudioManager.Instance.ResumeMusic();
    }

    private void OnDestroy()
    {
        AudioManager.Instance.PauseMusic();
    }
}
