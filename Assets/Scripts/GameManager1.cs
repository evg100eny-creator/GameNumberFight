using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager1 : MonoBehaviour
{
    [DllImport("__Internal")]
    private static extern void ShowAdvInMainScene1();

    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private Button _reloadSceneButton;

    public void ReloadSceneButton()
    {
        AudioManager.Instance.PauseMusic();
        ShowAdvInMainScene1();
    }

    public void ReloadScene()
    {
        StartCoroutine(ReloadSceneAfterDelay());
    }

    IEnumerator ReloadSceneAfterDelay()
    {
        AudioManager.Instance.ResumeMusic();

        _reloadSceneButton.interactable = false;

        float _elapsedTime = 0f;

        while (_elapsedTime < 3f)
        {
            _canvasGroup.alpha = Mathf.Lerp(1f, 0f, _elapsedTime / 3f);
            _elapsedTime += Time.deltaTime;
            yield return null;
        }

        _canvasGroup.alpha = 0f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
