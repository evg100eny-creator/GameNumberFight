using System.Collections;
using UnityEngine;

public class FadeInCanvas : MonoBehaviour
{
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private float _fadeDuration = 3.0f;

    private void Start()
    {
        _canvasGroup.alpha = 0f;

        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        float _elapsedTime = 0f;

        while (_elapsedTime < _fadeDuration)
        {
            _canvasGroup.alpha = Mathf.Lerp(0f, 1f, _elapsedTime / _fadeDuration);
            _elapsedTime += Time.deltaTime;
            yield return null;
        }

        _canvasGroup.alpha = 1f;
    }
}
