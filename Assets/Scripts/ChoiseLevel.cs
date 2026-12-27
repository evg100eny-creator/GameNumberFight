using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChoiseLevel : MonoBehaviour
{
    [DllImport("__Internal")]
    private static extern void ChooseLevelScene1();
    
    [DllImport("__Internal")]
    private static extern void ChooseLevelScene2();
    
    [DllImport("__Internal")]
    private static extern void ChooseLevelScene3();

    [SerializeField] private GameObject _canvasMain;
    [SerializeField] private GameObject _canvasRules;

    public void ShowAdvScene1Btn()
    {
        AudioManager.Instance.PauseMusic();
        ChooseLevelScene1();
    }
    
    public void ShowAdvScene2Btn()
    {
        AudioManager.Instance.PauseMusic();
        ChooseLevelScene2();
    }
    
    public void ShowAdvScene3Btn()
    {
        AudioManager.Instance.PauseMusic();
        ChooseLevelScene3();
    }

    public void OpenScene1()
    {
        SceneManager.LoadScene("Scene 1");

        AudioManager.Instance.ResumeMusic();
    }

    public void OpenScene2()
    {
        SceneManager.LoadScene("Scene 2");

        AudioManager.Instance.ResumeMusic();
    }
    
    public void OpenScene3()
    {
        SceneManager.LoadScene("Scene 3");

        AudioManager.Instance.ResumeMusic();
    }

    public void OpenRules()
    {
        _canvasMain.SetActive(false);
        _canvasRules.SetActive(true);
    }
    
    public void CloseRules()
    {
        SceneManager.LoadScene("ChooseLevel");
    }
}
