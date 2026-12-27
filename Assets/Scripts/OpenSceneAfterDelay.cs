using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OpenSceneAfterDelay : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(WaitAndOpenScene());
    }

    IEnumerator WaitAndOpenScene()
    {
        yield return new WaitForSeconds(0.1f);

        SceneManager.LoadScene("ChooseLevel");
    }
}